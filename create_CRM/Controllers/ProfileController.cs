using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using create_CRM.Data;
using create_CRM.Models;
using create_CRM.Services;

namespace create_CRM.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly CurrentMasterService _currentMasterService;
        private readonly UserManager<IdentityUser> _userManager;

        public ProfileController(
            ApplicationDbContext context,
            CurrentMasterService currentMasterService,
            UserManager<IdentityUser> userManager)
        {
            _context = context;
            _currentMasterService = currentMasterService;
            _userManager = userManager;
        }

        private int GetCurrentMasterId()
        {
            return _currentMasterService.GetCurrentMasterId();
        }

    
        public async Task<IActionResult> Index()
        {
            var masterId = GetCurrentMasterId();
            var master = await _context.Masters
                .FirstOrDefaultAsync(m => m.Id == masterId);

            if (master == null)
            {
                return NotFound();
            }

            var model = new ProfileViewModel
            {
                Id = master.Id,
                FullName = master.FullName,
                Email = master.Email,
                Phone = master.Phone ?? "",
                VkLink = master.VkLink ?? "",
                ShopName = master.ShopName,
                AboutText = master.AboutText ?? "",
                LogoPath = master.LogoPath ?? ""
            };

            return View(model);
        }

        public async Task<IActionResult> Edit()
        {
            var masterId = GetCurrentMasterId();
            var master = await _context.Masters
                .FirstOrDefaultAsync(m => m.Id == masterId);

            if (master == null)
            {
                return NotFound();
            }

            var model = new ProfileEditViewModel
            {
                Id = master.Id,
                FullName = master.FullName,
                Email = master.Email,
                Phone = master.Phone ?? "",
                VkLink = master.VkLink ?? ""
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ProfileEditViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var masterId = GetCurrentMasterId();
            var master = await _context.Masters
                .FirstOrDefaultAsync(m => m.Id == masterId);

            if (master == null)
            {
                return NotFound();
            }
            master.FullName = model.FullName;
            master.Phone = model.Phone;
            master.VkLink = model.VkLink;

            if (master.Email != model.Email)
            {
                master.Email = model.Email;

                 var user = await _userManager.FindByEmailAsync(master.Email);
                if (user != null)
                {
                     var token = await _userManager.GenerateChangeEmailTokenAsync(user, model.Email);
                    await _userManager.ChangeEmailAsync(user, model.Email, token);
                }
            }

            await _context.SaveChangesAsync();

            TempData["Success"] = "Профиль успешно обновлён!";
            return RedirectToAction(nameof(Index));
        }

        public IActionResult ChangePassword()
        {
            return View(new ChangePasswordViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return NotFound();
            }

            var result = await _userManager.ChangePasswordAsync(user, model.CurrentPassword, model.NewPassword);

            if (result.Succeeded)
            {
                await _userManager.UpdateSecurityStampAsync(user);
                TempData["Success"] = "Пароль успешно изменён!";
                return RedirectToAction(nameof(Index));
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(model);
        }
    }
}