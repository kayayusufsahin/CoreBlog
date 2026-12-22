using Microsoft.AspNetCore.Identity;

namespace entity.conti
{
    public class userapp : IdentityUser<int>
    {
        public string? namesurname { get; set; }

        public string? imageurl { get; set; }
    }
}
