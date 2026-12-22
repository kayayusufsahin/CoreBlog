using bussineslayer.Abstract;
using dataacseslayer.abstrac;
using entity.conti;
using Microsoft.AspNetCore.Identity;

namespace bussineslayer.contrete
{
    public class WriterManeger : IwriterServis
    {
        private readonly IwriterDal _IwriterDal;
        private readonly PasswordHasher<writer> _hasher = new();

        public WriterManeger(IwriterDal ıwriterDal)
        {
            _IwriterDal = ıwriterDal;
        }

        public List<writer> GETLİST() => _IwriterDal.getlisrall();

        public List<writer> GetwrtierbyID(int id) => _IwriterDal.getlisral(x => x.yazarID == id);

        public writer? GetByMail(string? mail)
        {
            if (string.IsNullOrWhiteSpace(mail)) return null;
            return _IwriterDal.getlisral(x => x.writermail == mail).FirstOrDefault();
        }

        public bool MailExists(string mail, int? exceptId = null) =>
            _IwriterDal.count(x => x.writermail == mail && (exceptId == null || x.yazarID != exceptId)) > 0;

        public writer? ValidateLogin(string mail, string password)
        {
            var w = GetByMail(mail?.Trim());
            if (w == null || string.IsNullOrEmpty(password)) return null;

            // 1) Hash'li şifre kontrolü
            if (LooksHashed(w.writerpassword))
            {
                var result = _hasher.VerifyHashedPassword(w, w.writerpassword, password);
                if (result == PasswordVerificationResult.Failed) return null;
                if (result == PasswordVerificationResult.SuccessRehashNeeded)
                {
                    SetPassword(w, password);
                    _IwriterDal.update(w);
                }
                return w;
            }

            // 2) Eski projeden kalan düz metin şifre -> doğruysa hash'le
            if (w.writerpassword == password)
            {
                SetPassword(w, password);
                _IwriterDal.update(w);
                return w;
            }

            return null;
        }

        public void SetPassword(writer w, string plainPassword)
        {
            w.writerpassword = _hasher.HashPassword(w, plainPassword);
        }

        private static bool LooksHashed(string? value)
        {
            // ASP.NET Identity v3 hash'leri base64 ve en az 60 karakterdir
            if (string.IsNullOrEmpty(value) || value.Length < 60) return false;
            try
            {
                var bytes = Convert.FromBase64String(value);
                return bytes.Length > 0 && bytes[0] == 0x01;
            }
            catch (FormatException)
            {
                return false;
            }
        }

        public int Count() => _IwriterDal.count();

        public void Tadd(writer t) => _IwriterDal.insert(t);

        public void Tdelete(writer t) => _IwriterDal.delete(t);

        public writer? TgetbyID(int id) => _IwriterDal.getById(id);

        public void Tupdate(writer t) => _IwriterDal.update(t);
    }
}
