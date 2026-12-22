using entity.conti;
using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "E-posta adresi zorunludur.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
        public string Mail { get; set; } = string.Empty;

        [Required(ErrorMessage = "Şifre zorunludur.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        public bool RememberMe { get; set; }

        public string? ReturnUrl { get; set; }
    }

    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Ad soyad zorunludur.")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Ad soyad 2-50 karakter olmalıdır.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "E-posta adresi zorunludur.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
        public string Mail { get; set; } = string.Empty;

        [Required(ErrorMessage = "Şifre zorunludur.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Şifre tekrarı zorunludur.")]
        [DataType(DataType.Password)]
        [Compare(nameof(Password), ErrorMessage = "Şifreler uyuşmuyor.")]
        public string ConfirmPassword { get; set; } = string.Empty;

        [Url(ErrorMessage = "Geçerli bir resim adresi (URL) giriniz.")]
        public string? ImageUrl { get; set; }

        [Range(typeof(bool), "true", "true", ErrorMessage = "Kullanım koşullarını kabul etmelisiniz.")]
        public bool AcceptTerms { get; set; }
    }

    public class ProfileViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ad soyad zorunludur.")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Ad soyad 2-50 karakter olmalıdır.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "E-posta adresi zorunludur.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
        public string Mail { get; set; } = string.Empty;

        [StringLength(1000)]
        public string? About { get; set; }

        public string? ImageUrl { get; set; }

        public IFormFile? ImageFile { get; set; }

        [DataType(DataType.Password)]
        public string? NewPassword { get; set; }

        [DataType(DataType.Password)]
        [Compare(nameof(NewPassword), ErrorMessage = "Şifreler uyuşmuyor.")]
        public string? ConfirmPassword { get; set; }
    }

    public class BlogIndexViewModel
    {
        public X.PagedList.IPagedList<blog> Blogs { get; set; } = null!;
        public string? Search { get; set; }
        public int? KatagoriId { get; set; }
        public string? KatagoriName { get; set; }
    }

    public class ChatContactViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Image { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public bool IsOnline { get; set; }
        public int Unread { get; set; }
    }

    public class ChatIndexViewModel
    {
        public int CurrentUserId { get; set; }
        public string CurrentUserName { get; set; } = string.Empty;
        public List<ChatContactViewModel> Contacts { get; set; } = new();
        public int? SelectedUserId { get; set; }
    }

    public class AdminDashboardViewModel
    {
        public int BlogCount { get; set; }
        public int WriterCount { get; set; }
        public int CategoryCount { get; set; }
        public int CommentCount { get; set; }
        public int UnreadContactCount { get; set; }
        public int SubscriberCount { get; set; }
        public List<blog> LatestBlogs { get; set; } = new();
        public List<cotact> LatestContacts { get; set; } = new();
    }

    public class EmployeeDto
    {
        public int ID { get; set; }
        public string? Name { get; set; }
    }
}
