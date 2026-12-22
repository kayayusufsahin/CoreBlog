using entity.conti;

namespace bussineslayer.Abstract
{
    public interface InewsletterServis
    {
        // false dönerse e-posta zaten kayıtlıdır
        bool addnewslitter(Newsletter newsletter);

        List<Newsletter> GetAll();

        Newsletter? GetById(int id);

        void Delete(Newsletter newsletter);
    }
}
