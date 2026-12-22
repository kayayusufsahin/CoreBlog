using dataacseslayer.abstrac;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    [AllowAnonymous]
    public class AboutController : Controller
    {
        private readonly IAboutdal _about;

        public AboutController(IAboutdal about)
        {
            _about = about;
        }

        public IActionResult Index()
        {
            return View(_about.getlisrall().FirstOrDefault());
        }
    }

    [AllowAnonymous]
    public class HomeController : Controller
    {
        // Eski şablon ana sayfası yerine blog ana sayfasına yönlendir
        public IActionResult Index() => RedirectToAction("Index", "blogController1");

        public IActionResult Privacy() => View();

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }

    [AllowAnonymous]
    public class Errorpagecontroller1 : Controller
    {
        public IActionResult Index(int code)
        {
            ViewBag.Code = code == 0 ? 404 : code;
            ViewBag.Message = code switch
            {
                403 => "Bu sayfaya erişim yetkiniz yok.",
                500 => "Sunucuda bir hata oluştu.",
                _ => "Aradığınız sayfa bulunamadı."
            };
            return View();
        }
    }
}
