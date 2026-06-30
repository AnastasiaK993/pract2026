using create_CRM.Data;
using create_CRM.Models;
using create_CRM.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace create_CRM.Controllers
{
    public class ShopController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly CurrentMasterService _currentMasterService;

        public ShopController(ApplicationDbContext context, CurrentMasterService currentMasterService)
        {
            _context = context;
            _currentMasterService = currentMasterService;
        }

        public async Task<IActionResult> Index()
        {
            var masters = await _context.Masters.ToListAsync();
            return View(masters);
        }

        public async Task<IActionResult> MasterShop(int masterId, string searchString = null)
        {
            var master = await _context.Masters.FindAsync(masterId);
            if (master == null) return NotFound();

            var products = _context.Products
                .Where(p => p.MasterId == masterId && p.Stock > 0)
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                products = products.Where(p =>
                    p.Name.Contains(searchString) ||
                    (p.Description != null && p.Description.Contains(searchString)));
            }

            ViewBag.Master = master;
            ViewBag.SearchString = searchString;
            ViewBag.PrimaryColor = master.PrimaryColor ?? "#0d6efd";
            ViewBag.SecondaryColor = master.SecondaryColor ?? "#6c757d";
            ViewBag.FontFamily = master.FontFamily ?? "Inter";
            ViewBag.HeaderBg = master.HeaderBackground ?? master.PrimaryColor ?? "#0d6efd";
            ViewBag.HeaderText = master.HeaderTextColor ?? "#ffffff";
            ViewBag.BodyBg = master.BodyBackground ?? "#f8f9fa";
            ViewBag.CardBg = master.CardBackground ?? "#ffffff";
            ViewBag.ButtonBg = master.ButtonBackground ?? master.PrimaryColor ?? "#0d6efd";
            ViewBag.ButtonText = master.ButtonTextColor ?? "#ffffff";
            ViewBag.FooterBg = master.FooterBackground ?? "#212529";
            ViewBag.FooterText = master.FooterTextColor ?? "#dee2e6";
            ViewBag.MainText = master.MainText ?? "#212529";
            ViewBag.BannerHeight = master.BannerHeight ?? "300px";
            ViewBag.FooterHeight = master.FooterHeight ?? "auto";
            ViewBag.SelectedTemplate = master.SelectedTemplate ?? "custom";

            return View(await products.ToListAsync());
        }

        public async Task<IActionResult> ShopByName(string shopName)
        {
            var master = await _context.Masters
                .FirstOrDefaultAsync(m => m.ShopName == shopName);
            if (master == null) return NotFound();

            var products = await _context.Products
                .Where(p => p.MasterId == master.Id && p.Stock > 0)
                .ToListAsync();

            ViewBag.Master = master;
            return View("MasterShop", products);
        }

        public async Task<IActionResult> ProductDetails(int id)
        {
            var product = await _context.Products
                .Include(p => p.Master)
                .FirstOrDefaultAsync(p => p.Id == id);
            if (product == null) return NotFound();

            var master = product.Master;

            ViewBag.Master = master;
            ViewBag.PrimaryColor = master?.PrimaryColor ?? "#0d6efd";
            ViewBag.SecondaryColor = master?.SecondaryColor ?? "#6c757d";
            ViewBag.FontFamily = master?.FontFamily ?? "Inter";
            ViewBag.HeaderBg = master?.HeaderBackground ?? master?.PrimaryColor ?? "#0d6efd";
            ViewBag.HeaderText = master?.HeaderTextColor ?? "#ffffff";
            ViewBag.BodyBg = master?.BodyBackground ?? "#f8f9fa";
            ViewBag.CardBg = master?.CardBackground ?? "#ffffff";
            ViewBag.ButtonBg = master?.ButtonBackground ?? master?.PrimaryColor ?? "#0d6efd";
            ViewBag.ButtonText = master?.ButtonTextColor ?? "#ffffff";
            ViewBag.FooterBg = master?.FooterBackground ?? "#212529";
            ViewBag.FooterText = master?.FooterTextColor ?? "#dee2e6";
            ViewBag.MainText = master?.MainText ?? "#212529";
            ViewBag.BannerHeight = master?.BannerHeight ?? "300px";
            ViewBag.FooterHeight = master?.FooterHeight ?? "auto";
            ViewBag.CurrentMasterId = GetCurrentMasterId();

            return View(product);
        }

        private int GetCurrentMasterId()
        {
            return _currentMasterService.GetCurrentMasterId();
        }
    }
}