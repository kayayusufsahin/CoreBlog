using bussineslayer.Abstract;
using bussineslayer.validationrules;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Infrastructure;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class WriterController : Controller
    {
        private static readonly string[] AllowedImageExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".webp" };

        private readonly IwriterServis _writers;
        private readonly IWebHostEnvironment _env;

        public WriterController(IwriterServis writers, IWebHostEnvironment env)
        {
            _writers = writers;
            _env = env;
        }

        // Eski boş "yazar paneli" sayfası -> Dashboard'a yönlendir
        public IActionResult Index() => RedirectToAction("Index", "Dashboard");

        [HttpGet]
        public IActionResult writerprofil()
        {
            var w = _writers.TgetbyID(User.GetUserId());
            if (w == null) return RedirectToAction("Logout", "Login");

            return View(new ProfileViewModel
            {
                Id = w.yazarID,
                Name = w.yazarName,
                Mail = w.writermail,
                About = w.writerabout,
                ImageUrl = w.writeriamge
            });
        }

        [HttpPost]
        public async Task<IActionResult> writerprofil(ProfileViewModel model)
        {
            // Kullanıcı sadece KENDİ profilini güncelleyebilir (formdaki Id'ye güvenilmez)
            var w = _writers.TgetbyID(User.GetUserId());
            if (w == null) return RedirectToAction("Logout", "Login");
            model.Id = w.yazarID;

            if (_writers.MailExists(model.Mail.Trim(), w.yazarID))
                ModelState.AddModelError(nameof(model.Mail), "Bu e-posta adresi başka bir hesapta kullanılıyor.");

            if (!string.IsNullOrEmpty(model.NewPassword))
            {
                var pwError = PasswordRules.Check(model.NewPassword);
                if (pwError != null) ModelState.AddModelError(nameof(model.NewPassword), pwError);
            }

            string? uploadedPath = null;
            if (model.ImageFile != null && model.ImageFile.Length > 0)
            {
                var ext = Path.GetExtension(model.ImageFile.FileName).ToLowerInvariant();
                if (!AllowedImageExtensions.Contains(ext))
                    ModelState.AddModelError(nameof(model.ImageFile), "Sadece jpg, png, gif veya webp yükleyebilirsiniz.");
                else if (model.ImageFile.Length > 2 * 1024 * 1024)
                    ModelState.AddModelError(nameof(model.ImageFile), "Resim en fazla 2 MB olabilir.");
                else
                {
                    var folder = Path.Combine(_env.WebRootPath, "uploads", "writers");
                    Directory.CreateDirectory(folder);
                    var fileName = $"{w.yazarID}_{Guid.NewGuid():N}{ext}";
                    await using var stream = System.IO.File.Create(Path.Combine(folder, fileName));
                    await model.ImageFile.CopyToAsync(stream);
                    uploadedPath = "/uploads/writers/" + fileName;
                }
            }

            if (!ModelState.IsValid)
            {
                model.ImageUrl ??= w.writeriamge;
                return View(model);
            }

            w.yazarName = model.Name.Trim();
            w.writermail = model.Mail.Trim();
            w.writerabout = model.About;
            w.writeriamge = uploadedPath ?? (string.IsNullOrWhiteSpace(model.ImageUrl) ? w.writeriamge : model.ImageUrl.Trim());
            if (!string.IsNullOrEmpty(model.NewPassword))
                _writers.SetPassword(w, model.NewPassword);

            _writers.Tupdate(w);

            // İsim / mail / resim değiştiyse oturum bilgilerini yenile
            await AuthHelper.SignInWriterAsync(HttpContext, w, rememberMe: false);

            TempData["Success"] = "Profiliniz güncellendi.";
            return RedirectToAction(nameof(writerprofil));
        }
    }
}
