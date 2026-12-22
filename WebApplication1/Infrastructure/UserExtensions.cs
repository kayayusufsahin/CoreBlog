using System.Security.Claims;

namespace WebApplication1.Infrastructure
{
    public static class UserExtensions
    {
        /// <summary>Giriş yapmış yazarın ID'si (yazarID). Giriş yoksa 0 döner.</summary>
        public static int GetUserId(this ClaimsPrincipal? user)
        {
            var value = user?.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(value, out var id) ? id : 0;
        }

        public static string GetDisplayName(this ClaimsPrincipal? user) =>
            user?.FindFirstValue("FullName") ?? user?.Identity?.Name ?? string.Empty;

        public static string? GetImage(this ClaimsPrincipal? user) =>
            user?.FindFirstValue("Image");
    }

    public static class TextHelper
    {
        /// <summary>Metni güvenli şekilde kısaltır (eski Substring(0,10) hatası yerine).</summary>
        public static string Shorten(string? text, int length)
        {
            if (string.IsNullOrEmpty(text)) return string.Empty;
            text = text.Trim();
            return text.Length <= length ? text : text[..length].TrimEnd() + "...";
        }

        public static string Image(string? url, string fallback = "/web/images/b1.jpg") =>
            string.IsNullOrWhiteSpace(url) ? fallback : url;

        public static string Avatar(string? url) =>
            string.IsNullOrWhiteSpace(url) ? "/writer/assets/images/faces/face1.jpg" : url;
    }
}
