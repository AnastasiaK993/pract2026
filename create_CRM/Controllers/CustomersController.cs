using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using create_CRM.Data;
using create_CRM.Models;
using create_CRM.Services;

namespace create_CRM.Controllers
{
    [Authorize]
    public class CustomersController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly CurrentMasterService _currentMasterService;

        public CustomersController(ApplicationDbContext context, CurrentMasterService currentMasterService)
        {
            _context = context;
            _currentMasterService = currentMasterService;
        }

        private int GetCurrentMasterId()
        {
            return _currentMasterService.GetCurrentMasterId();
        }

        public async Task<IActionResult> Index(string searchString = null)
        {
            var masterId = GetCurrentMasterId();

            var customers = _context.Customers
                .Include(c => c.Orders)
                .ThenInclude(o => o.OrderItems)
                .Where(c => c.MasterId == masterId)
                .OrderByDescending(c => c.LastOrderDate ?? c.FirstOrderDate)
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                customers = customers.Where(c =>
                    c.Name.Contains(searchString) ||
                    c.Email.Contains(searchString) ||
                    c.Phone.Contains(searchString));
            }

            ViewBag.SearchString = searchString;
            return View(await customers.ToListAsync());
        }

       public async Task<IActionResult> Details(int id)
        {
            var masterId = GetCurrentMasterId();

            var customer = await _context.Customers
                .Include(c => c.Orders)
                    .ThenInclude(o => o.OrderItems)
                        .ThenInclude(oi => oi.Product)
                .Include(c => c.Orders)
                    .ThenInclude(o => o.Master)
                .FirstOrDefaultAsync(c => c.Id == id && c.MasterId == masterId);

            if (customer == null)
            {
                return NotFound();
            }

             ViewBag.ActiveOrders = customer.Orders.Where(o => o.Status != "Завершён" && o.Status != "Отменён").ToList();
            ViewBag.CompletedOrders = customer.Orders.Where(o => o.Status == "Завершён" || o.Status == "Отменён").ToList();

            return View(customer);
        }

       public async Task<IActionResult> Edit(int id)
        {
            var masterId = GetCurrentMasterId();

            var customer = await _context.Customers
                .FirstOrDefaultAsync(c => c.Id == id && c.MasterId == masterId);

            if (customer == null)
            {
                return NotFound();
            }

            var model = new CustomerEditViewModel
            {
                Id = customer.Id,
                Name = customer.Name,
                Email = customer.Email,
                Phone = customer.Phone,
                Address = customer.Address,
                Comment = customer.Comment
            };

            return View(model);
        }

         [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CustomerEditViewModel model)
        {
            if (id != model.Id)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var masterId = GetCurrentMasterId();
            var customer = await _context.Customers
                .FirstOrDefaultAsync(c => c.Id == id && c.MasterId == masterId);

            if (customer == null)
            {
                return NotFound();
            }

            customer.Name = model.Name;
            customer.Email = model.Email;
            customer.Phone = model.Phone;
            customer.Address = model.Address;
            customer.Comment = model.Comment;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Данные клиента обновлены!";
            return RedirectToAction(nameof(Details), new { id });
        }

        
        public async Task<IActionResult> Delete(int id)
        {
            var masterId = GetCurrentMasterId();

            var customer = await _context.Customers
                .Include(c => c.Orders)
                .FirstOrDefaultAsync(c => c.Id == id && c.MasterId == masterId);

            if (customer == null)
            {
                return NotFound();
            }

            return View(customer);
        }
        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var masterId = GetCurrentMasterId();

            var customer = await _context.Customers
                .Include(c => c.Orders)
                .FirstOrDefaultAsync(c => c.Id == id && c.MasterId == masterId);

            if (customer != null)
            {
              
                if (customer.Orders.Any(o => o.Status != "Завершён" && o.Status != "Отменён"))
                {
                    TempData["Error"] = "Нельзя удалить клиента с активными заказами.";
                    return RedirectToAction(nameof(Details), new { id });
                }

                _context.Customers.Remove(customer);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Клиент удалён!";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}