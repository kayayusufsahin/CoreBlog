using bussineslayer.Abstract;
using bussineslayer.validationrules;
using entity.conti;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using WebApplication1.Infrastructure;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    /// <summary>
    /// Yönetim paneli. Eskiden [AllowAnonymous] ile herkese açıktı; artık sadece Admin rolü erişebilir.
    /// Giriş ekranı: /Login/Admin
    /// </summary>
    [Authorize(Roles = Roles.Admin)]
    public class AdminController : Controller
    {
        private readonly Iblogservis _blogs;
        private readonly Ikatagoriservis _katagoriler;
        private readonly IwriterServis _writers;
        private readonly IcommentServis _comments;
        private readonly Icontactservis _contacts;
        private readonly InewsletterServis _newsletter;
        private readonly IHttpClientFactory _httpFactory;
        private readonly IConfiguration _config;

        public AdminController(Iblogservis blogs, Ikatagoriservis katagoriler, IwriterServis writers,
            IcommentServis comments, Icontactservis contacts, InewsletterServis newsletter,
            IHttpClientFactory httpFactory, IConfiguration config)
        {
            _blogs = blogs;
            _katagoriler = katagoriler;
            _writers = writers;
            _comments = comments;
            _contacts = contacts;
            _newsletter = newsletter;
            _httpFactory = httpFactory;
            _config = config;
        }

        // ------------------------------------------------------------------ Panel
        public IActionResult Index()
        {
            var model = new AdminDashboardViewModel
            {
                BlogCount = _blogs.Count(),
                WriterCount = _writers.Count(),
                CategoryCount = _katagoriler.Count(),
                CommentCount = _comments.Count(),
                UnreadContactCount = _contacts.CountUnread(),
                SubscriberCount = _newsletter.GetAll().Count,
                LatestBlogs = _blogs.getlastblogs(5),
                LatestContacts = _contacts.GetAll().Take(5).ToList()
            };
            return View(model);
        }

        // ------------------------------------------------------------------ Kategoriler
        public IActionResult Categories()
        {
            var blogs = _blogs.GETLİST();
            ViewBag.BlogCounts = blogs.GroupBy(b => b.katagoriID).ToDictionary(g => g.Key, g => g.Count());
            return View(_katagoriler.GETLİST().OrderBy(x => x.katagoriName).ToList());
        }

        [HttpGet]
        public IActionResult CategoryEdit(int? id)
        {
            if (id == null) return View(new katagori { katagoristatus = true });
            var k = _katagoriler.TgetbyID(id.Value);
            return k == null ? NotFound() : View(k);
        }

        [HttpPost]
        public IActionResult CategoryEdit(katagori p)
        {
            var result = new katagorivalidator().Validate(p);
            foreach (var e in result.Errors) ModelState.AddModelError(e.PropertyName, e.ErrorMessage);
            if (!result.IsValid) return View(p);

            if (p.katagoriID == 0)
            {
                _katagoriler.Tadd(p);
                TempData["Success"] = "Kategori eklendi.";
            }
            else
            {
                var existing = _katagoriler.TgetbyID(p.katagoriID);
                if (existing == null) return NotFound();
                existing.katagoriName = p.katagoriName;
                existing.katagoriDescription = p.katagoriDescription;
                existing.katagoristatus = p.katagoristatus;
                _katagoriler.Tupdate(existing);
                TempData["Success"] = "Kategori güncellendi.";
            }
            return RedirectToAction(nameof(Categories));
        }

        [HttpPost]
        public IActionResult CategoryToggle(int id)
        {
            var k = _katagoriler.TgetbyID(id);
            if (k == null) return NotFound();
            k.katagoristatus = !k.katagoristatus;
            _katagoriler.Tupdate(k);
            return RedirectToAction(nameof(Categories));
        }

        [HttpPost]
        public IActionResult CategoryDelete(int id)
        {
            var k = _katagoriler.TgetbyID(id);
            if (k == null) return NotFound();
            if (_blogs.GETLİST().Any(b => b.katagoriID == id))
            {
                TempData["Error"] = "Bu kategoriye ait bloglar var. Önce blogları silin veya kategoriyi pasif yapın.";
                return RedirectToAction(nameof(Categories));
            }
            _katagoriler.Tdelete(k);
            TempData["Success"] = "Kategori silindi.";
            return RedirectToAction(nameof(Categories));
        }

        // ------------------------------------------------------------------ Bloglar
        public IActionResult Blogs()
        {
            return View(_blogs.getbloglistWithKataogri());
        }

        [HttpPost]
        public IActionResult BlogDelete(int id)
        {
            var b = _blogs.TgetbyID(id);
            if (b == null) return NotFound();
            _blogs.Tdelete(b);
            TempData["Success"] = "Blog silindi.";
            return RedirectToAction(nameof(Blogs));
        }

        // ------------------------------------------------------------------ Yazarlar
        public IActionResult Writers()
        {
            var blogs = _blogs.GETLİST();
            ViewBag.BlogCounts = blogs.GroupBy(b => b.yazarID).ToDictionary(g => g.Key, g => g.Count());
            return View(_writers.GETLİST().OrderBy(x => x.yazarName).ToList());
        }

        [HttpPost]
        public IActionResult WriterToggle(int id)
        {
            var w = _writers.TgetbyID(id);
            if (w == null) return NotFound();
            if (w.yazarID == User.GetUserId())
            {
                TempData["Error"] = "Kendi hesabınızı pasif yapamazsınız.";
                return RedirectToAction(nameof(Writers));
            }
            w.writerstatuc = AuthHelper.IsActive(w) ? "false" : "true";
            _writers.Tupdate(w);
            TempData["Success"] = $"{w.yazarName} {(AuthHelper.IsActive(w) ? "aktif" : "pasif")} yapıldı.";
            return RedirectToAction(nameof(Writers));
        }

        [HttpPost]
        public IActionResult WriterRole(int id)
        {
            var w = _writers.TgetbyID(id);
            if (w == null) return NotFound();
            if (w.yazarID == User.GetUserId())
            {
                TempData["Error"] = "Kendi yetkinizi değiştiremezsiniz.";
                return RedirectToAction(nameof(Writers));
            }
            w.writerrole = w.writerrole == Roles.Admin ? Roles.Writer : Roles.Admin;
            _writers.Tupdate(w);
            TempData["Success"] = $"{w.yazarName} artık {(w.writerrole == Roles.Admin ? "yönetici" : "yazar")}.";
            return RedirectToAction(nameof(Writers));
        }

        // ------------------------------------------------------------------ Yorumlar
        public IActionResult Comments()
        {
            ViewBag.BlogTitles = _blogs.GETLİST().ToDictionary(b => b.blogID, b => b.title);
            return View(_comments.GetAll());
        }

        [HttpPost]
        public IActionResult CommentToggle(int id)
        {
            var c = _comments.getbyID(id);
            if (c == null) return NotFound();
            c.commentstatus = c.commentstatus == "true" ? "false" : "true";
            _comments.updatecomment(c);
            return RedirectToAction(nameof(Comments));
        }

        [HttpPost]
        public IActionResult CommentDelete(int id)
        {
            var c = _comments.getbyID(id);
            if (c == null) return NotFound();
            _comments.deletecomment(c);
            TempData["Success"] = "Yorum silindi.";
            return RedirectToAction(nameof(Comments));
        }

        // ------------------------------------------------------------------ İletişim mesajları
        public IActionResult Contacts()
        {
            return View(_contacts.GetAll());
        }

        public IActionResult ContactDetail(int id)
        {
            var c = _contacts.GetById(id);
            if (c == null) return NotFound();
            if (c.contactstatus)
            {
                c.contactstatus = false; // okundu
                _contacts.Update(c);
            }
            return View(c);
        }

        [HttpPost]
        public IActionResult ContactDelete(int id)
        {
            var c = _contacts.GetById(id);
            if (c == null) return NotFound();
            _contacts.Delete(c);
            TempData["Success"] = "Mesaj silindi.";
            return RedirectToAction(nameof(Contacts));
        }

        // ------------------------------------------------------------------ Bülten aboneleri
        public IActionResult Newsletter()
        {
            return View(_newsletter.GetAll());
        }

        [HttpPost]
        public IActionResult NewsletterDelete(int id)
        {
            var n = _newsletter.GetById(id);
            if (n == null) return NotFound();
            _newsletter.Delete(n);
            TempData["Success"] = "Abone silindi.";
            return RedirectToAction(nameof(Newsletter));
        }

        // ------------------------------------------------------------------ REST API demo (BlogApidemo projesi)
        public async Task<IActionResult> Employees()
        {
            var baseUrl = _config["Api:BaseUrl"] ?? "https://localhost:7189/";
            ViewBag.ApiUrl = baseUrl;
            try
            {
                var client = _httpFactory.CreateClient();
                client.Timeout = TimeSpan.FromSeconds(5);
                var response = await client.GetAsync(new Uri(new Uri(baseUrl), "api/Default"));
                response.EnsureSuccessStatusCode();
                var json = await response.Content.ReadAsStringAsync();
                return View(JsonConvert.DeserializeObject<List<EmployeeDto>>(json) ?? new List<EmployeeDto>());
            }
            catch (Exception ex)
            {
                ViewBag.Error = "API'ye ulaşılamadı. BlogApidemo projesinin çalıştığından emin olun. (" + ex.Message + ")";
                return View(new List<EmployeeDto>());
            }
        }
    }
}
