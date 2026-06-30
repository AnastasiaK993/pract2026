using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using create_CRM.Data;
using create_CRM.Models;
using create_CRM.Services;
using System.Text.Json;

namespace create_CRM.Controllers
{
    [Authorize]
    public class OrdersController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly CurrentMasterService _currentMasterService;
        private readonly EmailSender _emailSender; 

        public OrdersController(ApplicationDbContext context, CurrentMasterService currentMasterService, EmailSender emailSender)
        {
            _context = context;
            _currentMasterService = currentMasterService;
            _emailSender = emailSender; 
        }

        private int GetCurrentMasterId()
        {
            return _currentMasterService.GetCurrentMasterId();
        }

        public async Task<IActionResult> Index(string statusFilter = null, string searchString = null)
        {
            var masterId = GetCurrentMasterId();

            var orders = _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .Where(o => o.MasterId == masterId)
                .OrderByDescending(o => o.CreatedAt)
                .AsQueryable();

            if (!string.IsNullOrEmpty(statusFilter))
            {
                orders = orders.Where(o => o.Status == statusFilter);
            }

            if (!string.IsNullOrEmpty(searchString))
            {
                orders = orders.Where(o =>
                    o.Customer.Name.Contains(searchString) ||
                    o.Customer.Email.Contains(searchString) ||
                    o.Customer.Phone.Contains(searchString));
            }

            // Получаем дополнительные стадии
            var master = await _context.Masters.FindAsync(masterId);
            var extraStages = JsonSerializer.Deserialize<List<string>>(master?.ExtraStagesJson ?? "[]") ?? new List<string>();
            var allStatuses = new List<string> { "Новый", "В работе", "Доставлен", "Завершён" };
            allStatuses.AddRange(extraStages);

            ViewBag.StatusFilter = statusFilter;
            ViewBag.SearchString = searchString;
            ViewBag.Statuses = allStatuses;

            return View(await orders.ToListAsync());
        }

       
        public async Task<IActionResult> Details(int id)
        {
            var masterId = GetCurrentMasterId();

            var order = await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .FirstOrDefaultAsync(o => o.Id == id && o.MasterId == masterId);

            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

       
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var masterId = GetCurrentMasterId();

            var products = await _context.Products
                .Where(p => p.MasterId == masterId && p.Stock > 0)
                .ToListAsync();

            ViewBag.Products = products;
            return View(new OrderCreateViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Create(OrderCreateViewModel model)
        {
            var masterId = GetCurrentMasterId();

            if (!ModelState.IsValid)
            {
                ViewBag.Products = await _context.Products
                    .Where(p => p.MasterId == masterId && p.Stock > 0)
                    .ToListAsync();
                return View(model);
            }

            var customer = await _context.Customers
                .FirstOrDefaultAsync(c => c.Email == model.CustomerEmail && c.MasterId == masterId);

            if (customer == null)
            {
                customer = new Customer
                {
                    Name = model.CustomerName,
                    Email = model.CustomerEmail,
                    Phone = model.CustomerPhone,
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
                Status = model.Status ?? "Новый",
                CustomerComment = model.Comment,
                DeliveryAddress = model.DeliveryAddress,
                CreatedAt = DateTime.Now,
                TotalAmount = 0,
                StatusHistoryJson = JsonSerializer.Serialize(new List<OrderHistoryEntry>
                {
                    new OrderHistoryEntry { Date = DateTime.Now, OldStatus = "", NewStatus = model.Status ?? "Новый" }
                })
            };

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            decimal totalAmount = 0;
            foreach (var item in model.SelectedProducts)
            {
                if (item.Quantity > 0)
                {
                    var product = await _context.Products.FindAsync(item.ProductId);
                    if (product != null && product.MasterId == masterId)
                    {
                        var orderItem = new OrderItem
                        {
                            OrderId = order.Id,
                            ProductId = product.Id,
                            Quantity = item.Quantity,
                            PriceAtPurchase = product.Price
                        };
                        _context.OrderItems.Add(orderItem);
                        totalAmount += product.Price * item.Quantity;
                        product.Stock -= item.Quantity;
                    }
                }
            }

            order.TotalAmount = totalAmount;
            await _context.SaveChangesAsync();

            customer.TotalOrdersCount++;
            customer.TotalSpent += totalAmount;
            customer.LastOrderDate = DateTime.Now;
            await _context.SaveChangesAsync();

            var master = await _context.Masters.FindAsync(masterId);
            if (master != null && !string.IsNullOrEmpty(master.Email))
            {
                try
                {
                    await _emailSender.SendEmailAsync(
                        master.Email,
                        "🛒 Новый заказ!",
                        $@"
                        <h2>У вас новый заказ!</h2>
                        <p><strong>Заказ №{order.Id}</strong></p>
                        <p><strong>Клиент:</strong> {customer.Name}</p>
                        <p><strong>Сумма:</strong> {order.TotalAmount.ToString("C")}</p>
                        <p><a href='https://localhost:7257/Orders/Details/{order.Id}'>Перейти к заказу</a></p>
                        "
                    );
                }
                catch { }
            }

            TempData["Success"] = "Заявка успешно создана!";
            return RedirectToAction(nameof(Details), new { id = order.Id });
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var masterId = GetCurrentMasterId();

            var order = await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .FirstOrDefaultAsync(o => o.Id == id && o.MasterId == masterId);

            if (order == null)
            {
                return NotFound();
            }

            var products = await _context.Products
                .Where(p => p.MasterId == masterId)
                .ToListAsync();

            var model = new OrderEditViewModel
            {
                OrderId = order.Id,
                CustomerName = order.Customer.Name,
                CustomerEmail = order.Customer.Email,
                CustomerPhone = order.Customer.Phone,
                DeliveryAddress = order.DeliveryAddress,
                Comment = order.CustomerComment,
                Status = order.Status,
                StatusHistory = JsonSerializer.Deserialize<List<OrderHistoryEntry>>(order.StatusHistoryJson ?? "[]") ?? new List<OrderHistoryEntry>(),
                OrderItems = order.OrderItems.Select(oi => new OrderItemEditViewModel
                {
                    ProductId = oi.ProductId,
                    ProductName = oi.Product?.Name ?? "",
                    Quantity = oi.Quantity,
                    Price = oi.PriceAtPurchase
                }).ToList()
            };

            ViewBag.Products = products;
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, OrderEditViewModel model)
        {
            if (id != model.OrderId)
            {
                return NotFound();
            }

            var masterId = GetCurrentMasterId();

            if (!ModelState.IsValid)
            {
                ViewBag.Products = await _context.Products
                    .Where(p => p.MasterId == masterId)
                    .ToListAsync();
                return View(model);
            }

            var order = await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .FirstOrDefaultAsync(o => o.Id == id && o.MasterId == masterId);

            if (order == null)
            {
                return NotFound();
            }

            order.Customer.Name = model.CustomerName;
            order.Customer.Email = model.CustomerEmail;
            order.Customer.Phone = model.CustomerPhone;
            order.DeliveryAddress = model.DeliveryAddress;
            order.CustomerComment = model.Comment;

            if (order.Status != model.Status)
            {
                var oldStatus = order.Status;
                order.Status = model.Status;

                var history = JsonSerializer.Deserialize<List<OrderHistoryEntry>>(order.StatusHistoryJson ?? "[]") ?? new List<OrderHistoryEntry>();
                history.Add(new OrderHistoryEntry
                {
                    Date = DateTime.Now,
                    OldStatus = oldStatus,
                    NewStatus = model.Status
                });
                order.StatusHistoryJson = JsonSerializer.Serialize(history);
            }

            _context.OrderItems.RemoveRange(order.OrderItems);

            decimal totalAmount = 0;
            foreach (var item in model.OrderItems)
            {
                if (item.Quantity > 0)
                {
                    var product = await _context.Products.FindAsync(item.ProductId);
                    if (product != null && product.MasterId == masterId)
                    {
                        var orderItem = new OrderItem
                        {
                            OrderId = order.Id,
                            ProductId = product.Id,
                            Quantity = item.Quantity,
                            PriceAtPurchase = product.Price
                        };
                        _context.OrderItems.Add(orderItem);
                        totalAmount += product.Price * item.Quantity;
                    }
                }
            }

            order.TotalAmount = totalAmount;
            await _context.SaveChangesAsync();

            TempData["Success"] = "Заявка успешно обновлена!";
            return RedirectToAction(nameof(Details), new { id = order.Id });
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var masterId = GetCurrentMasterId();

            var order = await _context.Orders
                .Include(o => o.Customer)
                .FirstOrDefaultAsync(o => o.Id == id && o.MasterId == masterId);

            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var masterId = GetCurrentMasterId();

            var order = await _context.Orders
                .Include(o => o.OrderItems)
                .FirstOrDefaultAsync(o => o.Id == id && o.MasterId == masterId);

            if (order != null)
            {
                _context.OrderItems.RemoveRange(order.OrderItems);
                _context.Orders.Remove(order);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Заявка успешно удалена!";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> ChangeStatus(int id, string newStatus)
        {
            var masterId = GetCurrentMasterId();

            var order = await _context.Orders
                .Include(o => o.Customer)
                .FirstOrDefaultAsync(o => o.Id == id && o.MasterId == masterId);

            if (order == null)
            {
                return NotFound();
            }  var statusOrder = new Dictionary<string, int>
            {
                { "Новый", 0 },
                { "В работе", 1 },
                { "Доставлен", 2 },
                { "Завершён", 3 }
            };

            var master = await _context.Masters.FindAsync(masterId);
            var extraStages = JsonSerializer.Deserialize<List<string>>(master?.ExtraStagesJson ?? "[]") ?? new List<string>();
            for (int i = 0; i < extraStages.Count; i++)
            {
                statusOrder[extraStages[i]] = 4 + i;
            }

            int currentIndex = statusOrder.ContainsKey(order.Status) ? statusOrder[order.Status] : 0;
            int newIndex = statusOrder.ContainsKey(newStatus) ? statusOrder[newStatus] : 0;

            if (newIndex < currentIndex)
            {
                TempData["Error"] = "Нельзя вернуть заказ на предыдущую стадию!";
                return RedirectToAction(nameof(Details), new { id });
            }

            var oldStatus = order.Status;
            order.Status = newStatus;

            var history = JsonSerializer.Deserialize<List<OrderHistoryEntry>>(order.StatusHistoryJson ?? "[]") ?? new List<OrderHistoryEntry>();
            history.Add(new OrderHistoryEntry
            {
                Date = DateTime.Now,
                OldStatus = oldStatus,
                NewStatus = newStatus
            });
            order.StatusHistoryJson = JsonSerializer.Serialize(history);

            await _context.SaveChangesAsync();

            if (order.Customer != null && !string.IsNullOrEmpty(order.Customer.Email))
            {
                try
                {
                    await _emailSender.SendEmailAsync(
                        order.Customer.Email,
                        $"📦 Заказ №{order.Id} — статус изменён",
                        $@"
                        <h2>Статус заказа изменён</h2>
                        <p><strong>Заказ №{order.Id}</strong></p>
                        <p><strong>Новый статус:</strong> {newStatus}</p>
                        <p><strong>Предыдущий статус:</strong> {oldStatus}</p>
                        <hr />
                        <p>С уважением,<br/>МастерскаЯ</p>
                        "
                    );
                }
                catch { }
            }

            TempData["Success"] = $"Статус изменён на '{newStatus}'";
            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpPost]
        public async Task<IActionResult> AddProductToOrder(int orderId, int productId, int quantity)
        {
            var masterId = GetCurrentMasterId();

            var order = await _context.Orders
                .Include(o => o.OrderItems)
                .FirstOrDefaultAsync(o => o.Id == orderId && o.MasterId == masterId);

            if (order == null)
            {
                return NotFound();
            }

            var product = await _context.Products
                .FirstOrDefaultAsync(p => p.Id == productId && p.MasterId == masterId);

            if (product == null)
            {
                return NotFound();
            }

            var existingItem = order.OrderItems.FirstOrDefault(oi => oi.ProductId == productId);
            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
            }
            else
            {
                var orderItem = new OrderItem
                {
                    OrderId = order.Id,
                    ProductId = product.Id,
                    Quantity = quantity,
                    PriceAtPurchase = product.Price
                };
                _context.OrderItems.Add(orderItem);
            }

            order.TotalAmount = order.OrderItems.Sum(oi => oi.PriceAtPurchase * oi.Quantity);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Details), new { id = orderId });
        }

        [HttpPost]
        public async Task<IActionResult> RemoveProductFromOrder(int orderId, int orderItemId)
        {
            var masterId = GetCurrentMasterId();

            var order = await _context.Orders
                .Include(o => o.OrderItems)
                .FirstOrDefaultAsync(o => o.Id == orderId && o.MasterId == masterId);

            if (order == null)
            {
                return NotFound();
            }

            var item = order.OrderItems.FirstOrDefault(oi => oi.Id == orderItemId);
            if (item != null)
            {
                _context.OrderItems.Remove(item);
                order.TotalAmount = order.OrderItems.Sum(oi => oi.PriceAtPurchase * oi.Quantity);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Details), new { id = orderId });
        }
    }
}