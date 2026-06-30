using create_CRM.Data;
using create_CRM.Models;
using create_CRM.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace create_CRM.Controllers
{
    public class CartController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly Services.CurrentMasterService _currentMasterService;

     
        private readonly EmailSender _emailSender;

        public CartController(ApplicationDbContext context, CurrentMasterService currentMasterService, EmailSender emailSender)
        {
            _context = context;
            _currentMasterService = currentMasterService;
            _emailSender = emailSender;
        }
        private int GetCurrentMasterId()
        {
            return _currentMasterService.GetCurrentMasterId();
        }

        public IActionResult Index()
        {
            var cart = GetCart();
            return View(cart);
        }

         [HttpPost]
        public IActionResult Add(int productId, int quantity = 1)
        {
            var product = _context.Products
                .Include(p => p.Master)
                .FirstOrDefault(p => p.Id == productId);

            if (product == null)
            {
                return NotFound();
            }

             var currentMasterId = GetCurrentMasterId();
            if (currentMasterId == product.MasterId && User.Identity.IsAuthenticated)
            {
                TempData["Error"] = "Вы не можете купить свой собственный товар!";
                return RedirectToAction("ProductDetails", "Shop", new { id = productId });
            }

            var cart = GetCart();
            var item = cart.FirstOrDefault(i => i.ProductId == productId);

            if (item == null)
            {
                cart.Add(new CartItem
                {
                    ProductId = productId,
                    ProductName = product.Name,
                    Price = product.Price,
                    Quantity = quantity,
                    ImagePath = product.ImagePath,
                    MasterId = product.MasterId 
                });
            }
            else
            {
                item.Quantity += quantity;
            }

            SaveCart(cart);
            TempData["Success"] = "Товар добавлен в корзину!";
            return RedirectToAction("Index");
        }

         [HttpPost]
        public IActionResult Remove(int productId)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(i => i.ProductId == productId);
            if (item != null)
            {
                cart.Remove(item);
            }
            SaveCart(cart);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult UpdateQuantity(int productId, int quantity)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(i => i.ProductId == productId);
            if (item != null)
            {
                if (quantity <= 0)
                {
                    cart.Remove(item);
                }
                else
                {
                    item.Quantity = quantity;
                }
            }
            SaveCart(cart);
            return RedirectToAction("Index");
        }

       public IActionResult Checkout()
        {
            var cart = GetCart();
            if (!cart.Any())
            {
                return RedirectToAction("Index");
            }

            ViewBag.Total = cart.Sum(i => i.Price * i.Quantity);
            return View(new OrderViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Checkout(OrderViewModel model)
        {
            var cart = GetCart();
            if (!cart.Any())
            {
                return RedirectToAction("Index");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Total = cart.Sum(i => i.Price * i.Quantity);
                return View(model);
            }

          var invalidItems = cart.Where(i => i.MasterId == 0).ToList();
            if (invalidItems.Any())
            {
                TempData["Error"] = "Некоторые товары недоступны для заказа. Попробуйте обновить страницу.";
                return RedirectToAction("Index");
            }

            var masterIds = cart.Select(i => i.MasterId).Distinct().ToList();
            var existingMasters = await _context.Masters
                .Where(m => masterIds.Contains(m.Id))
                .Select(m => m.Id)
                .ToListAsync();

            var missingMasters = masterIds.Except(existingMasters).ToList();
            if (missingMasters.Any())
            {
                TempData["Error"] = "Некоторые товары недоступны для заказа. Мастер не найден.";
                return RedirectToAction("Index");
            }

             foreach (var group in cart.GroupBy(i => i.MasterId))
            {
                var masterId = group.Key;

                 var masterExists = await _context.Masters.AnyAsync(m => m.Id == masterId);
                if (!masterExists)
                {
                    continue;
                }

                var customer = await _context.Customers
                    .FirstOrDefaultAsync(c => c.Email == model.Email && c.MasterId == masterId);

                if (customer == null)
                {
                    customer = new Customer
                    {
                        Name = model.FullName,
                        Email = model.Email,
                        Phone = model.Phone,
                        Address = model.DeliveryAddress,
                        Comment = model.Comment,
                        MasterId = masterId, 
                        FirstOrderDate = DateTime.Now,
                        TotalOrdersCount = 0,
                        TotalSpent = 0
                    };
                    _context.Customers.Add(customer);
                    await _context.SaveChangesAsync();
                }

                
                var order = new Order
                {
                    CustomerId = customer.Id,
                    MasterId = masterId,
                    Status = "Новый",
                    CustomerComment = model.Comment,
                    DeliveryAddress = model.DeliveryAddress,
                    CreatedAt = DateTime.Now,
                    TotalAmount = group.Sum(i => i.Price * i.Quantity),
                    StatusHistoryJson = JsonSerializer.Serialize(new List<OrderHistoryEntry>
    {
        new OrderHistoryEntry { Date = DateTime.Now, OldStatus = "", NewStatus = "Новый" }
    })
                };

                _context.Orders.Add(order);
                await _context.SaveChangesAsync();

               var master = await _context.Masters.FindAsync(masterId);
                if (master != null && !string.IsNullOrEmpty(master.Email))
                {
                    await _emailSender.SendEmailAsync(
                        master.Email,
                        "🛒 Новый заказ в вашем магазине!",
                        $@"
        <h2>У вас новый заказ!</h2>
        <p><strong>Заказ №{order.Id}</strong></p>
        <p><strong>Клиент:</strong> {customer.Name}</p>
        <p><strong>Телефон:</strong> {customer.Phone}</p>
        <p><strong>Email:</strong> {customer.Email}</p>
        <p><strong>Адрес доставки:</strong> {order.DeliveryAddress}</p>
        <p><strong>Сумма заказа:</strong> {order.TotalAmount.ToString("C")}</p>
        <p><strong>Комментарий:</strong> {order.CustomerComment ?? "Нет"}</p>
        <hr />
        <p><a href='https://localhost:7257/Orders/Details/{order.Id}'>Перейти к заказу</a></p>
        <p>С уважением,<br/>МастерскаЯ</p>
        "
                    );
                }


               foreach (var item in group)
                {
                    var orderItem = new OrderItem
                    {
                        OrderId = order.Id,
                        ProductId = item.ProductId,
                        Quantity = item.Quantity,
                        PriceAtPurchase = item.Price
                    };
                    _context.OrderItems.Add(orderItem);
                }

                customer.TotalOrdersCount++;
                customer.TotalSpent += order.TotalAmount;
                customer.LastOrderDate = DateTime.Now;
            }

            await _context.SaveChangesAsync();

            SaveCart(new List<CartItem>());

            TempData["Success"] = "Заказ успешно оформлен!";
            return RedirectToAction("Success");
        }
        public IActionResult Success()
        {
            return View();
        }

        public IActionResult Clear()
        {
            SaveCart(new List<CartItem>());
            return RedirectToAction("Index");
        }

        private List<CartItem> GetCart()
        {
            var cartJson = HttpContext.Session.GetString("Cart");
            if (string.IsNullOrEmpty(cartJson))
            {
                return new List<CartItem>();
            }
            return JsonSerializer.Deserialize<List<CartItem>>(cartJson) ?? new List<CartItem>();
        }

        private void SaveCart(List<CartItem> cart)
        {
            var cartJson = JsonSerializer.Serialize(cart);
            HttpContext.Session.SetString("Cart", cartJson);
        }
    }
}