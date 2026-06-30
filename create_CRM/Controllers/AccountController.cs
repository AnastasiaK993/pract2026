using create_CRM.Data;
using create_CRM.Models;
using create_CRM.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace create_CRM.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly ApplicationDbContext _context;
        private readonly CurrentMasterService _currentMasterService;
        private readonly EmailSender _emailSender;


        private int GetCurrentMasterId()
        {
            return _currentMasterService.GetCurrentMasterId();
        }
        public AccountController(
     UserManager<IdentityUser> userManager,
     SignInManager<IdentityUser> signInManager,
     ApplicationDbContext context,
     CurrentMasterService currentMasterService,
     EmailSender emailSender) 
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _context = context;
            _currentMasterService = currentMasterService;
            _emailSender = emailSender; 
        }

       
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

       
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = new IdentityUser
                {
                    UserName = model.Email,
                    Email = model.Email
                };

                var result = await _userManager.CreateAsync(user, model.Password);

                if (result.Succeeded)
                {
                 
                    var master = new Master
                    {
                        Email = model.Email,
                        FullName = model.FullName,
                        Phone = model.Phone,
                        ShopName = model.ShopName,
                        AboutText = "Расскажите о себе",
                        IdentityUserId = user.Id,
                    
                        RegisteredAt = DateTime.Now
                    };

                    _context.Masters.Add(master);
                    await _context.SaveChangesAsync();

                    await _signInManager.SignInAsync(user, isPersistent: false);
                    return RedirectToAction("Index", "Home");
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }
            return View(model);
        }

     
        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

    
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
        {
            if (ModelState.IsValid)
            {
                var result = await _signInManager.PasswordSignInAsync(
                    model.Email,
                    model.Password,
                    model.RememberMe,
                    lockoutOnFailure: false);

                if (result.Succeeded)
                {
                    if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                    {
                        return Redirect(returnUrl);
                    }
                    return RedirectToAction("Index", "Home");
                }

                ModelState.AddModelError(string.Empty, "Неверный email или пароль.");
            }
            return View(model);
        }

       
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }
  public IActionResult AccessDenied()
        {
            return View();
        }
        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return View();
        }

      

        [HttpPost]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
            {
                TempData["Success"] = "Если пользователь существует, код отправлен на почту.";
                return RedirectToAction("ForgotPasswordConfirmation");
            }

           var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var code = new Random().Next(100000, 999999).ToString(); 

            var resetCode = new PasswordResetCode
            {
                Email = model.Email,
                Code = code,
                Token = token,
                CreatedAt = DateTime.Now,
                IsUsed = false
            };
            _context.PasswordResetCodes.Add(resetCode);
            await _context.SaveChangesAsync();

             await _emailSender.SendEmailAsync(
                model.Email,
                "Код для сброса пароля",
                $@"
        <h2>Сброс пароля</h2>
        <p>Ваш код для подтверждения: <strong style='font-size: 24px;'>{code}</strong></p>
        <p>Введите этот код на сайте, чтобы сбросить пароль.</p>
        <p>Код действителен 15 минут.</p>
        <p>Если вы не запрашивали сброс пароля, просто проигнорируйте это письмо.</p>
        <p>С уважением,<br/>Мастерская</p>
        "
            );

            TempData["ResetEmail"] = model.Email;
            return RedirectToAction("VerifyCode");
        }
        [HttpGet]
        public IActionResult VerifyCode()
        {
            var email = TempData["ResetEmail"] as string;
            if (string.IsNullOrEmpty(email))
            {
                return RedirectToAction("ForgotPassword");
            }

            var model = new VerifyCodeViewModel { Email = email };
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> VerifyCode(VerifyCodeViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

             var resetCode = await _context.PasswordResetCodes
                .Where(c => c.Email == model.Email && c.Code == model.Code && !c.IsUsed)
                .OrderByDescending(c => c.CreatedAt).FirstOrDefaultAsync();

            if (resetCode == null)
            {
                ModelState.AddModelError(string.Empty, "Неверный код или код уже использован.");
                return View(model);
            }

            if (resetCode.IsExpired)
            {
                ModelState.AddModelError(string.Empty, "Код истёк. Запросите новый код.");
                return View(model);
            }

              resetCode.IsUsed = true;
            await _context.SaveChangesAsync();

            TempData["ResetToken"] = resetCode.Token;
            TempData["ResetEmail"] = model.Email;

            return RedirectToAction("ResetPassword");
        }
        [HttpGet]
        public IActionResult ResetPassword()
        {
            var token = TempData["ResetToken"] as string;
            var email = TempData["ResetEmail"] as string;

            if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(email))
            {
                return RedirectToAction("ForgotPassword");
            }

            var model = new ResetPasswordViewModel
            {
                Token = token,
                Email = email
            };
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "Пользователь не найден.");
                return View(model);
            }

            var result = await _userManager.ResetPasswordAsync(user, model.Token, model.Password);

            if (result.Succeeded)
            {
                TempData.Remove("ResetToken");
                TempData.Remove("ResetEmail");
                return RedirectToAction("ForgotPasswordConfirmation");
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(model);
        }
[HttpGet]
        public IActionResult ForgotPasswordConfirmation()
        {
            return View();
        }
    }
}