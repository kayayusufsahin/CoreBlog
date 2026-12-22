using bussineslayer.Abstract;
using entity.conti;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers
{
    [AllowAnonymous]
    public class contactController : Controller
    {
        private readonly Icontactservis _contacts;

        public contactController(Icontactservis contacts)
        {
            _contacts = contacts;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View(new cotact());
        }

        [HttpPost]
        public IActionResult Index(cotact p)
        {
            if (string.IsNullOrWhiteSpace(p.contactusername)) ModelState.AddModelError(nameof(p.contactusername), "Ad soyad zorunludur.");
            if (string.IsNullOrWhiteSpace(p.contactmail)) ModelState.AddModelError(nameof(p.contactmail), "E-posta zorunludur.");
            if (string.IsNullOrWhiteSpace(p.contactitle)) ModelState.AddModelError(nameof(p.contactitle), "Konu zorunludur.");
            if (string.IsNullOrWhiteSpace(p.contactmessage)) ModelState.AddModelError(nameof(p.contactmessage), "Mesaj zorunludur.");

            if (!ModelState.IsValid)
                return View(p);

            p.contactedate = DateTime.Now;
            p.contactstatus = true; // true = yeni / okunmamış
            _contacts.contactadd(p);

            TempData["Success"] = "Mesajınız bize ulaştı. En kısa sürede dönüş yapacağız.";
            return RedirectToAction(nameof(Index));
        }
    }
}
