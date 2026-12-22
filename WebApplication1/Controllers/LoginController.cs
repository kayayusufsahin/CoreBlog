using bussineslayer.Abstract;
using entity.conti;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Infrastructure;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    /// <summary>
    /// Eski "girişcontrol" controller'ının yerine geldi.
    ///   /Login/Index  -> yazar girişi
    ///   /Login/Admin  -> admin girişi (sadece Admin rolündeki hesaplar)
    /// </summary>
    public class LoginController : Controller
    {
        private readonly IwriterServis _writers;

        public LoginController(IwriterServis writers)
        {
            _writers = writers;
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult Index(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectAfterLogin(null, User.IsInRole(Roles.Admin));

            return View(new LoginViewModel { ReturnUrl = returnUrl });
        }

        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> Index(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var w = _writers.ValidateLogin(model.Mail, model.Password);
            if (w == null)
            {
                ModelState.AddModelError(string.Empty, "E-posta adresi veya şifre hatalı.");
                return View(model);
            }
            if (!AuthHelper.IsActive(w))
            {
                ModelState.AddModelError(string.Empty, "Hesabınız pasif durumda. Lütfen yönetici ile iletişime geçin.");
                return View(model);
            }

            await AuthHelper.SignInWriterAsync(HttpContext, w, model.RememberMe);
            return RedirectAfterLogin(model.ReturnUrl, w.writerrole == Roles.Admin);
        }

        // ------------------------------------------------------------------
        // ADMIN GİRİŞİ
        // ------------------------------------------------------------------
        [AllowAnonymous]
        [HttpGet]
        public IActionResult Admin(string? returnUrl = null)
        {
            if (User.IsInRole(Roles.Admin))
                return RedirectToAction("Index", "Admin");

            return View(new LoginViewModel { ReturnUrl = returnUrl });
        }

        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> Admin(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var w = _writers.ValidateLogin(model.Mail, model.Password);
            if (w == null || w.writerrole != Roles.Admin)
            {
                ModelState.AddModelError(string.Empty, "Bilgiler hatalı veya bu hesabın yönetici yetkisi yok.");
                return View(model);
            }
            if (!AuthHelper.IsActive(w))
            {
                ModelState.AddModelError(string.Empty, "Hesap pasif durumda.");
                return View(model);
            }

            await AuthHelper.SignInWriterAsync(HttpContext, w, model.RememberMe);

            if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
                return LocalRedirect(model.ReturnUrl);

            return RedirectToAction("Index", "Admin");
        }

        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            var wasAdmin = User.IsInRole(Roles.Admin);
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            TempData["Success"] = "Başarıyla çıkış yaptınız.";
            return wasAdmin ? RedirectToAction(nameof(Admin)) : RedirectToAction("Index", "blogController1");
        }

        [AllowAnonymous]
        public IActionResult AccessDenied()
        {
            return View();
        }

        private IActionResult RedirectAfterLogin(string? returnUrl, bool isAdmin)
        {
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return LocalRedirect(returnUrl);

            return isAdmin ? RedirectToAction("Index", "Admin") : RedirectToAction("Index", "Dashboard");
        }
    }
}
