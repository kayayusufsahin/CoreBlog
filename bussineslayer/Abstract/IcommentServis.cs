using entity.conti;

namespace bussineslayer.Abstract
{
    public interface IcommentServis
    {
        // Bloga ait yayındaki yorumlar
        List<comment> GETLİST(int id);

        // Tüm yorumlar (admin)
        List<comment> GetAll();

        void addcomment(comment comment);

        void deletecomment(comment comment);

        void updatecomment(comment comment);

        comment? getbyID(int id);

        int Count();
    }
}
