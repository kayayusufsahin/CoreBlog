using entity.conti;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;

namespace WebApplication1.Infrastructure
{
    public static class AuthHelper
    {
        public static bool IsActive(writer w) => !string.Equals(w.writerstatuc, "false", StringComparison.OrdinalIgnoreCase);

        public static async Task SignInWriterAsync(HttpContext http, writer w, bool rememberMe)
        {
            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, w.yazarID.ToString()),
                new(ClaimTypes.Name, w.writermail),
                new(ClaimTypes.Email, w.writermail),
                new("FullName", w.yazarName ?? w.writermail),
                new("Image", TextHelper.Avatar(w.writeriamge)),
                new(ClaimTypes.Role, string.IsNullOrWhiteSpace(w.writerrole) ? Roles.Writer : w.writerrole)
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var props = new AuthenticationProperties
            {
                IsPersistent = rememberMe,
                ExpiresUtc = rememberMe ? DateTimeOffset.UtcNow.AddDays(14) : null
            };

            await http.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity), props);
        }
    }
}
