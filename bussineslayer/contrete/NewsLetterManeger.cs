using bussineslayer.Abstract;
using dataacseslayer.abstrac;
using entity.conti;

namespace bussineslayer.contrete
{
    public class NewsLetterManeger : InewsletterServis
    {
        private readonly InewsLetterdal _ınewsLetterdal;

        public NewsLetterManeger(InewsLetterdal ınewsLetterdal)
        {
            _ınewsLetterdal = ınewsLetterdal;
        }

        public bool addnewslitter(Newsletter newsletter)
        {
            var mail = (newsletter.mail ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(mail) || _ınewsLetterdal.count(x => x.mail == mail) > 0)
            {
                return false;
            }

            newsletter.mail = mail;
            _ınewsLetterdal.insert(newsletter);
            return true;
        }

        public List<Newsletter> GetAll() => _ınewsLetterdal.getlisrall();

        public Newsletter? GetById(int id) => _ınewsLetterdal.getById(id);

        public void Delete(Newsletter newsletter) => _ınewsLetterdal.delete(newsletter);
    }
}
