using bussineslayer.Abstract;
using bussineslayer.validationrules;
using entity.conti;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Infrastructure;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    [AllowAnonymous]
    public class RegisterController : Controller
    {
        private readonly IwriterServis _writers;

        public RegisterController(IwriterServis writers)
        {
            _writers = writers;
        }

        [HttpGet]
        public IActionResult Index()
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index", "Dashboard");
            return View(new RegisterViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Index(RegisterViewModel model)
        {
            var pwError = PasswordRules.Check(model.Password);
            if (pwError != null) ModelState.AddModelError(nameof(model.Password), pwError);

            if (!string.IsNullOrWhiteSpace(model.Mail) && _writers.MailExists(model.Mail.Trim()))
                ModelState.AddModelError(nameof(model.Mail), "Bu e-posta adresi ile zaten kayıt olunmuş.");

            var w = new writer
            {
                yazarName = model.Name?.Trim() ?? string.Empty,
                writermail = model.Mail?.Trim() ?? string.Empty,
                writeriamge = string.IsNullOrWhiteSpace(model.ImageUrl) ? null : model.ImageUrl.Trim(),
                writerabout = "",
                writerstatuc = "true",
                writerrole = Roles.Writer
            };

            var result = new WriterValidator().Validate(w);
            foreach (var e in result.Errors)
            {
                var key = e.PropertyName == nameof(writer.yazarName) ? nameof(model.Name) : nameof(model.Mail);
                if (!ModelState.ContainsKey(key) || ModelState[key]!.Errors.Count == 0)
                    ModelState.AddModelError(key, e.ErrorMessage);
            }

            if (!ModelState.IsValid)
                return View(model);

            _writers.SetPassword(w, model.Password);
            _writers.Tadd(w);

            // Kayıttan sonra otomatik giriş
            await AuthHelper.SignInWriterAsync(HttpContext, w, rememberMe: false);
            TempData["Success"] = "Kaydınız tamamlandı, hoş geldiniz!";
            return RedirectToAction("Index", "Dashboard");
        }
    }
}
