using bussineslayer.Abstract;
using dataacseslayer.abstrac;
using entity.conti;

namespace bussineslayer.contrete
{
    public class contactManeger : Icontactservis
    {
        private readonly IcontactDal _ıcontactDal;

        public contactManeger(IcontactDal ıcontactDal)
        {
            _ıcontactDal = ıcontactDal;
        }

        public void contactadd(cotact cotact) => _ıcontactDal.insert(cotact);

        public List<cotact> GetAll() =>
            _ıcontactDal.getlisrall().OrderByDescending(x => x.contactedate).ToList();

        public cotact? GetById(int id) => _ıcontactDal.getById(id);

        public void Delete(cotact cotact) => _ıcontactDal.delete(cotact);

        public void Update(cotact cotact) => _ıcontactDal.update(cotact);

        // contactstatus = true -> okunmamış (yeni) mesaj
        public int CountUnread() => _ıcontactDal.count(x => x.contactstatus);
    }
}
