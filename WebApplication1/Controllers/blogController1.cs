using bussineslayer.Abstract;
using bussineslayer.validationrules;
using entity.conti;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WebApplication1.Infrastructure;
using WebApplication1.Models;
using X.PagedList.Extensions;

namespace WebApplication1.Controllers
{
    public class BlogController1 : Controller
    {
        private const int PageSize = 6;

        private readonly Iblogservis _blogs;
        private readonly Ikatagoriservis _katagoriler;

        public BlogController1(Iblogservis blogs, Ikatagoriservis katagoriler)
        {
            _blogs = blogs;
            _katagoriler = katagoriler;
        }

        // ------------------------------------------------------------------
        // HERKESE AÇIK SAYFALAR
        // ------------------------------------------------------------------

        /// <summary>Ana sayfa: arama + kategori filtresi + sayfalama</summary>
        [AllowAnonymous]
        public IActionResult Index(string? search, int? katagoriId, int page = 1)
        {
            var values = _blogs.getbloglistWithKataogri().AsEnumerable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.Trim();
                values = values.Where(x =>
                    x.title.Contains(s, StringComparison.OrdinalIgnoreCase) ||
                    x.blogcontent.Contains(s, StringComparison.OrdinalIgnoreCase));
            }

            string? katagoriName = null;
            if (katagoriId.HasValue)
            {
                values = values.Where(x => x.katagoriID == katagoriId.Value);
                katagoriName = _katagoriler.TgetbyID(katagoriId.Value)?.katagoriName;
            }

            var model = new BlogIndexViewModel
            {
                Blogs = values.ToPagedList(page < 1 ? 1 : page, PageSize),
                Search = search,
                KatagoriId = katagoriId,
                KatagoriName = katagoriName
            };
            return View(model);
        }

        /// <summary>Blog detay sayfası</summary>
        [AllowAnonymous]
        public IActionResult BlogReadall(int id)
        {
            var value = _blogs.GetBlogWithDetails(id);
            if (value == null)
                return NotFound();

            ViewBag.i = id;
            return View(value);
        }

        // ------------------------------------------------------------------
        // YAZAR PANELİ (giriş gerekli)
        // ------------------------------------------------------------------

        public IActionResult Bloglistbywriterpanel()
        {
            var values = _blogs.GetBloglistWithKatagoriByWriter(User.GetUserId());
            return View(values);
        }

        [HttpGet]
        public IActionResult blogADDwriterpanel()
        {
            FillCategories();
            return View(new blog());
        }

        [HttpPost]
        public IActionResult blogADDwriterpanel(blog p)
        {
            p.yazarID = User.GetUserId();
            p.creatdate = DateTime.Now;

            if (!Validate(p))
            {
                FillCategories();
                return View(p);
            }

            _blogs.Tadd(p);
            TempData["Success"] = "Blog başarıyla eklendi.";
            return RedirectToAction(nameof(Bloglistbywriterpanel));
        }

        [HttpGet]
        public IActionResult editblog(int id)
        {
            var value = _blogs.TgetbyID(id);
            if (value == null) return NotFound();
            if (!CanManage(value)) return Forbid();

            FillCategories();
            return View(value);
        }

        [HttpPost]
        public IActionResult editblog(blog p)
        {
            var existing = _blogs.TgetbyID(p.blogID);
            if (existing == null) return NotFound();
            if (!CanManage(existing)) return Forbid();

            if (!Validate(p))
            {
                FillCategories();
                return View(p);
            }

            // Sadece düzenlenebilir alanlar güncellenir; yazar ve oluşturma tarihi korunur
            existing.title = p.title;
            existing.blogcontent = p.blogcontent;
            existing.blogbüyükresim = p.blogbüyükresim;
            existing.blogküçükresim = p.blogküçükresim;
            existing.katagoriID = p.katagoriID;
            _blogs.Tupdate(existing);

            TempData["Success"] = "Blog güncellendi.";
            return RedirectToAction(nameof(Bloglistbywriterpanel));
        }

        [HttpPost]
        public IActionResult deleteblog(int id)
        {
            var value = _blogs.TgetbyID(id);
            if (value == null) return NotFound();
            if (!CanManage(value)) return Forbid();

            _blogs.Tdelete(value);
            TempData["Success"] = "Blog silindi.";
            return RedirectToAction(nameof(Bloglistbywriterpanel));
        }

        // ------------------------------------------------------------------

        private bool CanManage(blog b) => b.yazarID == User.GetUserId() || User.IsInRole(Roles.Admin);

        private bool Validate(blog p)
        {
            var result = new blogvalidator().Validate(p);
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
            }
            return result.IsValid;
        }

        private void FillCategories()
        {
            ViewBag.i = _katagoriler.GetActive()
                .Select(x => new SelectListItem { Text = x.katagoriName, Value = x.katagoriID.ToString() })
                .ToList();
        }
    }
}
