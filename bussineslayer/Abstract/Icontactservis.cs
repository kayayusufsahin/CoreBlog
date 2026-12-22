using entity.conti;

namespace bussineslayer.Abstract
{
    public interface Icontactservis
    {
        void contactadd(cotact cotact);

        List<cotact> GetAll();

        cotact? GetById(int id);

        void Delete(cotact cotact);

        void Update(cotact cotact);

        int CountUnread();
    }
}
