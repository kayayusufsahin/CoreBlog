using entity.conti;

namespace bussineslayer.Abstract
{
    public interface IwriterServis : IGenericservis<writer>
    {
        List<writer> GetwrtierbyID(int id);

        writer? GetByMail(string? mail);

        bool MailExists(string mail, int? exceptId = null);

        /// <summary>Mail + şifre doğrular. Eski düz metin şifreler otomatik olarak hash'e çevrilir.</summary>
        writer? ValidateLogin(string mail, string password);

        void SetPassword(writer w, string plainPassword);

        int Count();
    }
}
