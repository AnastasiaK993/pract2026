using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using create_CRM.Data;
using create_CRM.Models;
using create_CRM.Services;

namespace create_CRM.Controllers
{
    [Authorize]
    public class ShopSettingsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly CurrentMasterService _currentMasterService;

        public ShopSettingsController(ApplicationDbContext context, CurrentMasterService currentMasterService)
        {
            _context = context;
            _currentMasterService = currentMasterService;
        }

        private int GetCurrentMasterId()
        {
            return _currentMasterService.GetCurrentMasterId();
        }

        public async Task<IActionResult> Index()
        {
            var masterId = GetCurrentMasterId();
            var master = await _context.Masters.FirstOrDefaultAsync(m => m.Id == masterId);
            if (master == null) return NotFound();

            var model = new ShopSettingsViewModel
            {
                ShopName = master.ShopName,
                ShopDescription = master.ShopDescription ?? "",
                AboutText = master.AboutText ?? "",
                LogoPath = master.LogoPath ?? "",
                BannerImagePath = master.BannerImagePath ?? "",
                PrimaryColor = master.PrimaryColor ?? "#0d6efd",
                SecondaryColor = master.SecondaryColor ?? "#6c757d",
                FontFamily = master.FontFamily ?? "Inter",
                HeaderBackground = master.HeaderBackground ?? "#0d6efd",
                HeaderTextColor = master.HeaderTextColor ?? "#ffffff",
                BodyBackground = master.BodyBackground ?? "#f8f9fa",
                CardBackground = master.CardBackground ?? "#ffffff",
                ButtonBackground = master.ButtonBackground ?? "#0d6efd",
                ButtonTextColor = master.ButtonTextColor ?? "#ffffff",
                FooterBackground = master.FooterBackground ?? "#212529",
                FooterTextColor = master.FooterTextColor ?? "#dee2e6",
                MainText = master.MainText ?? "#212529",
                IsPublished = master.IsPublished ?? false,
                SelectedTemplate = master.SelectedTemplate ?? "custom",
                FooterHeight = master.FooterHeight ?? "auto",
                BannerHeight = master.BannerHeight ?? "300px",
                Templates = new List<TemplateInfo>
                {
                    new TemplateInfo { Id = "light", Name = "☀️ Светлая", Description = "Светлая тема", PreviewColor = "#0d6efd", PreviewBg = "#ffffff" },
                    new TemplateInfo { Id = "dark", Name = "🌙 Тёмная", Description = "Тёмная тема", PreviewColor = "#0d6efd", PreviewBg = "#1a1a2e" },
                    new TemplateInfo { Id = "custom", Name = "🎨 Своя настройка", Description = "Индивидуальные настройки", PreviewColor = "#6c757d", PreviewBg = "#f8f9fa" }
                }
            };

            ViewBag.MasterId = masterId;
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> ApplyTemplate(string templateId)
        {
            var masterId = GetCurrentMasterId();
            var master = await _context.Masters.FirstOrDefaultAsync(m => m.Id == masterId);
            if (master == null) return NotFound();

            var oldLogo = master.LogoPath;
            var oldBanner = master.BannerImagePath;

            master.SelectedTemplate = templateId;

            if (templateId != "custom")
            {
                switch (templateId)
                {
                    case "light":
                        master.PrimaryColor = "#0d6efd";
                        master.SecondaryColor = "#6c757d";
                        master.MainText = "#212529";
                        master.HeaderBackground = "#0d6efd";
                        master.HeaderTextColor = "#ffffff";
                        master.BodyBackground = "#f8f9fa";
                        master.CardBackground = "#ffffff";
                        master.ButtonBackground = "#0d6efd";
                        master.ButtonTextColor = "#ffffff";
                        master.FooterBackground = "#212529";
                        master.FooterTextColor = "#dee2e6";
                        master.FontFamily = "Inter";
                        master.BannerHeight = "300px";
                        master.FooterHeight = "auto";
                        break;
                    case "dark":
                        master.PrimaryColor = "#0d6efd";
                        master.SecondaryColor = "#6c757d";
                        master.MainText = "#e0e0e0";
                        master.HeaderBackground = "#1a1a2e";
                        master.HeaderTextColor = "#ffffff";
                        master.BodyBackground = "#16213e";
                        master.CardBackground = "#1a1a2e";
                        master.ButtonBackground = "#0d6efd";
                        master.ButtonTextColor = "#ffffff";
                        master.FooterBackground = "#0f0f1a";
                        master.FooterTextColor = "#8892b0";
                        master.FontFamily = "Inter";
                        master.BannerHeight = "300px";
                        master.FooterHeight = "auto";
                        break;
                }
            }

            master.LogoPath = oldLogo;
            master.BannerImagePath = oldBanner;

            await _context.SaveChangesAsync();
            TempData["Success"] = $"Шаблон '{templateId}' применён!";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(ShopSettingsViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View("Index", model);
            }

            var masterId = GetCurrentMasterId();
            var master = await _context.Masters.FirstOrDefaultAsync(m => m.Id == masterId);
            if (master == null) return NotFound();

            master.ShopName = model.ShopName;
            master.ShopDescription = model.ShopDescription ?? "";
            master.AboutText = model.AboutText ?? "";
            master.LogoPath = model.LogoPath ?? "";
            master.BannerImagePath = model.BannerImagePath ?? "";

            master.PrimaryColor = model.PrimaryColor;
            master.SecondaryColor = model.SecondaryColor;
            master.FontFamily = model.FontFamily;
            master.HeaderBackground = model.HeaderBackground;
            master.HeaderTextColor = model.HeaderTextColor;
            master.BodyBackground = model.BodyBackground;
            master.CardBackground = model.CardBackground;
            master.ButtonBackground = model.ButtonBackground;
            master.ButtonTextColor = model.ButtonTextColor;
            master.FooterBackground = model.FooterBackground;
            master.FooterTextColor = model.FooterTextColor;
            master.MainText = model.MainText;
            master.IsPublished = model.IsPublished;
            master.SelectedTemplate = model.SelectedTemplate ?? "custom";
            master.FooterHeight = model.FooterHeight;
            master.BannerHeight = model.BannerHeight;

            await _context.SaveChangesAsync();

            TempData["Success"] = " Настройки сохранены!";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Publish()
        {
            var masterId = GetCurrentMasterId();
            var master = await _context.Masters.FirstOrDefaultAsync(m => m.Id == masterId);
            if (master == null) return NotFound();

            var hasProducts = await _context.Products.AnyAsync(p => p.MasterId == masterId);
            if (!hasProducts)
            {
                TempData["Error"] = "Добавьте хотя бы один товар!";
                return RedirectToAction(nameof(Index));
            }

            master.IsPublished = true;
            await _context.SaveChangesAsync();

            TempData["Success"] = " Магазин опубликован!";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Unpublish()
        {
            var masterId = GetCurrentMasterId();
            var master = await _context.Masters.FirstOrDefaultAsync(m => m.Id == masterId);
            if (master == null) return NotFound();

            master.IsPublished = false;
            await _context.SaveChangesAsync();

            TempData["Success"] = " Магазин снят с публикации.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Preview()
        {
            var masterId = GetCurrentMasterId();
            var master = await _context.Masters.FirstOrDefaultAsync(m => m.Id == masterId);
            if (master == null) return NotFound();

            var products = await _context.Products
                .Where(p => p.MasterId == masterId && p.Stock > 0)
                .ToListAsync();

            ViewBag.Master = master;
            ViewBag.PrimaryColor = master.PrimaryColor ?? "#0d6efd";
            ViewBag.SecondaryColor = master.SecondaryColor ?? "#6c757d";
            ViewBag.FontFamily = master.FontFamily ?? "Inter";
            ViewBag.HeaderBackground = master.HeaderBackground ?? "#0d6efd";
            ViewBag.HeaderTextColor = master.HeaderTextColor ?? "#ffffff";
            ViewBag.BodyBackground = master.BodyBackground ?? "#f8f9fa";
            ViewBag.CardBackground = master.CardBackground ?? "#ffffff";
            ViewBag.ButtonBackground = master.ButtonBackground ?? "#0d6efd";
            ViewBag.ButtonTextColor = master.ButtonTextColor ?? "#ffffff";
            ViewBag.FooterBackground = master.FooterBackground ?? "#212529";
            ViewBag.FooterTextColor = master.FooterTextColor ?? "#dee2e6";
            ViewBag.MainText = master.MainText ?? "#212529";
            ViewBag.SelectedTemplate = master.SelectedTemplate ?? "custom";
            ViewBag.BannerHeight = master.BannerHeight ?? "300px";
            ViewBag.FooterHeight = master.FooterHeight ?? "auto";
            ViewBag.EditMode = TempData["EditMode"] as bool? ?? false;

            return View(products);
        }

        [HttpPost]
        public async Task<IActionResult> SaveStyle([FromBody] StyleUpdateModel model)
        {
            try
            {
                var masterId = GetCurrentMasterId();
                var master = await _context.Masters.FirstOrDefaultAsync(m => m.Id == masterId);
                if (master == null) return NotFound();

                switch (model.PropertyName)
                {
                    case "HeaderBackground": master.HeaderBackground = model.Value; break;
                    case "HeaderTextColor": master.HeaderTextColor = model.Value; break;
                    case "BodyBackground": master.BodyBackground = model.Value; break;
                    case "CardBackground": master.CardBackground = model.Value; break;
                    case "ButtonBackground": master.ButtonBackground = model.Value; break;
                    case "ButtonTextColor": master.ButtonTextColor = model.Value; break;
                    case "FooterBackground": master.FooterBackground = model.Value; break;
                    case "FooterTextColor": master.FooterTextColor = model.Value; break;
                    case "PrimaryColor": master.PrimaryColor = model.Value; break;
                    case "SecondaryColor": master.SecondaryColor = model.Value; break;
                    case "MainText": master.MainText = model.Value; break;
                    case "FooterHeight": master.FooterHeight = model.Value; break;
                    case "BannerHeight": master.BannerHeight = model.Value; break;
                    default: return BadRequest(new { success = false, message = "Неизвестное свойство" });
                }

                await _context.SaveChangesAsync();
                return Ok(new { success = true, message = "Сохранено!" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public IActionResult ToggleEditMode([FromBody] EditModeModel model)
        {
            TempData["EditMode"] = model.EditMode;
            return Ok();
        }

        public class StyleUpdateModel
        {
            public string PropertyName { get; set; } = string.Empty;
            public string Value { get; set; } = string.Empty;
        }

        public class EditModeModel
        {
            public bool EditMode { get; set; }
        }
    }
}