using bussineslayer.Abstract;
using entity.conti;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers
{
    [AllowAnonymous]
    public class commentcontroller1 : Controller
    {
        private readonly IcommentServis _comments;
        private readonly Iblogservis _blogs;

        public commentcontroller1(IcommentServis comments, Iblogservis blogs)
        {
            _comments = comments;
            _blogs = blogs;
        }

        [HttpPost]
        public IActionResult partialaddcomment(comment p)
        {
            // Eskiden blogID = 14 sabit yazılıyordu; artık formdan gelen blog ID'si kullanılıyor
            if (_blogs.TgetbyID(p.blogID) == null)
                return NotFound();

            if (string.IsNullOrWhiteSpace(p.commentuserName) || string.IsNullOrWhiteSpace(p.commentcontent))
            {
                TempData["CommentError"] = "Ad soyad ve yorum alanları zorunludur.";
                return RedirectToAction("BlogReadall", "blogController1", new { id = p.blogID });
            }

            p.commentuserName = p.commentuserName.Trim();
            p.commentcontent = p.commentcontent.Trim();
            p.commentDate = DateTime.Now;
            p.commentstatus = "true";
            _comments.addcomment(p);

            TempData["CommentSuccess"] = "Yorumunuz eklendi. Teşekkürler!";
            return Redirect(Url.Action("BlogReadall", "blogController1", new { id = p.blogID }) + "#yorumlar");
        }
    }
}
