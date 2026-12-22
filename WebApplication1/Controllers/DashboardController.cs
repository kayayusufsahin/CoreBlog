using bussineslayer.Abstract;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Infrastructure;

namespace WebApplication1.Controllers
{
    /// <summary>Yazar paneli ana sayfası</summary>
    public class DashboardController : Controller
    {
        private readonly Iblogservis _blogs;
        private readonly Ikatagoriservis _katagoriler;
        private readonly IMessageServis _messages;

        public DashboardController(Iblogservis blogs, Ikatagoriservis katagoriler, IMessageServis messages)
        {
            _blogs = blogs;
            _katagoriler = katagoriler;
            _messages = messages;
        }

        public IActionResult Index()
        {
            var userId = User.GetUserId();
            ViewBag.v1 = _blogs.Count();                               // toplam blog sayısı
            ViewBag.v2 = _blogs.GetBloglistbyWriter(userId).Count;     // yazarın blog sayısı
            ViewBag.v3 = _katagoriler.Count();                         // kategori sayısı
            ViewBag.v4 = _messages.GetUnreadCount(userId);             // okunmamış mesaj
            return View();
        }
    }
}
