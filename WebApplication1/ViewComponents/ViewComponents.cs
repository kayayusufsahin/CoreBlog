using bussineslayer.Abstract;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Infrastructure;

// Tüm view component'ler artık DI ile servis alıyor (eskiden her biri "new context()" oluşturuyordu).
// Görünümleri: Views/Shared/Components/<Ad>/Default.cshtml

namespace WebApplication1.ViewComponents
{
    /// <summary>Yazar paneli dashboard'u: yazarın son blogları</summary>
    public class BloglistDashBoard : ViewComponent
    {
        private readonly Iblogservis _blogs;
        public BloglistDashBoard(Iblogservis blogs) => _blogs = blogs;

        public IViewComponentResult Invoke()
        {
            var values = _blogs.GetBloglistWithKatagoriByWriter(UserClaimsPrincipal.GetUserId()).Take(5).ToList();
            return View(values);
        }
    }

    /// <summary>Blog detay sayfasındaki yorumlar</summary>
    public class CommentList2 : ViewComponent
    {
        private readonly IcommentServis _comments;
        public CommentList2(IcommentServis comments) => _comments = comments;

        public IViewComponentResult Invoke(int id) => View(_comments.GETLİST(id));
    }

    /// <summary>Yazar paneli üst menü: son gelen mesajlar</summary>
    public class WriterPanelMesaj : ViewComponent
    {
        private readonly IMessageServis _messages;
        public WriterPanelMesaj(IMessageServis messages) => _messages = messages;

        public IViewComponentResult Invoke()
        {
            var userId = UserClaimsPrincipal.GetUserId();
            ViewBag.Unread = _messages.GetUnreadCount(userId);
            return View(_messages.GetLatestInbox(userId, 4));
        }
    }

    /// <summary>Blog sağ menü: kategoriler + blog sayıları</summary>
    public class katagriblogiçerik : ViewComponent
    {
        private readonly Ikatagoriservis _katagoriler;
        private readonly Iblogservis _blogs;

        public katagriblogiçerik(Ikatagoriservis katagoriler, Iblogservis blogs)
        {
            _katagoriler = katagoriler;
            _blogs = blogs;
        }

        public IViewComponentResult Invoke()
        {
            ViewBag.Counts = _blogs.GETLİST().GroupBy(b => b.katagoriID).ToDictionary(g => g.Key, g => g.Count());
            return View(_katagoriler.GetActive());
        }
    }

    /// <summary>Yazar paneli dashboard'u: kategoriler</summary>
    public class katagriblogiçerikDashBoard : ViewComponent
    {
        private readonly Ikatagoriservis _katagoriler;
        private readonly Iblogservis _blogs;

        public katagriblogiçerikDashBoard(Ikatagoriservis katagoriler, Iblogservis blogs)
        {
            _katagoriler = katagoriler;
            _blogs = blogs;
        }

        public IViewComponentResult Invoke()
        {
            var blogs = _blogs.GETLİST();
            ViewBag.Total = Math.Max(1, blogs.Count);
            ViewBag.Counts = blogs.GroupBy(b => b.katagoriID).ToDictionary(g => g.Key, g => g.Count());
            return View(_katagoriler.GETLİST());
        }
    }

    /// <summary>Footer: son 3 blog</summary>
    public class last3post : ViewComponent
    {
        private readonly Iblogservis _blogs;
        public last3post(Iblogservis blogs) => _blogs = blogs;

        public IViewComponentResult Invoke() => View(_blogs.getlastblogs(3));
    }

    /// <summary>Yazar paneli dashboard'u: yazar hakkında</summary>
    public class writeraboutDashBoard : ViewComponent
    {
        private readonly IwriterServis _writers;
        public writeraboutDashBoard(IwriterServis writers) => _writers = writers;

        public IViewComponentResult Invoke() => View(_writers.GetwrtierbyID(UserClaimsPrincipal.GetUserId()));
    }

    /// <summary>Yazar paneli üst menü: bildirimler (son yorumlar)</summary>
    public class writerbildirimleri : ViewComponent
    {
        private readonly IcommentServis _comments;
        private readonly Iblogservis _blogs;

        public writerbildirimleri(IcommentServis comments, Iblogservis blogs)
        {
            _comments = comments;
            _blogs = blogs;
        }

        public IViewComponentResult Invoke()
        {
            var myBlogs = _blogs.GetBloglistbyWriter(UserClaimsPrincipal.GetUserId()).ToDictionary(b => b.blogID, b => b.title);
            var comments = _comments.GetAll().Where(c => myBlogs.ContainsKey(c.blogID)).Take(4).ToList();
            ViewBag.BlogTitles = myBlogs;
            return View(comments);
        }
    }

    /// <summary>Blog detay: aynı yazarın diğer yazıları</summary>
    public class writerblog1 : ViewComponent
    {
        private readonly Iblogservis _blogs;
        public writerblog1(Iblogservis blogs) => _blogs = blogs;

        // Eskiden yazar ID'si 1 olarak sabitti
        public IViewComponentResult Invoke(int writerId, int exceptBlogId = 0)
        {
            var values = _blogs.GetBloglistbyWriter(writerId).Where(b => b.blogID != exceptBlogId).Take(4).ToList();
            return View(values);
        }
    }
}
