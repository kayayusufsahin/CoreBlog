using bussineslayer.Abstract;
using entity.conti;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Controllers
{
    [AllowAnonymous]
    public class NewsLetterController : Controller
    {
        private readonly InewsletterServis _newsletter;

        public NewsLetterController(InewsletterServis newsletter)
        {
            _newsletter = newsletter;
        }

        [HttpPost]
        public IActionResult addmail(Newsletter p, string? returnUrl)
        {
            if (string.IsNullOrWhiteSpace(p.mail) || !new EmailAddressAttribute().IsValid(p.mail))
            {
                TempData["NewsletterError"] = "Geçerli bir e-posta adresi giriniz.";
            }
            else
            {
                p.mailstatus = true;
                if (_newsletter.addnewslitter(p))
                    TempData["NewsletterSuccess"] = "Bültene abone oldunuz, teşekkürler!";
                else
                    TempData["NewsletterError"] = "Bu e-posta adresi zaten abone.";
            }

            // Eskiden boş bir partial sayfa dönüyordu; artık geldiği sayfaya geri döner
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return LocalRedirect(returnUrl);
            return RedirectToAction("Index", "blogController1");
        }
    }
}
