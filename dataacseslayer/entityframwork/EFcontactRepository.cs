using dataacseslayer.abstrac;
using dataacseslayer.concreat;
using dataacseslayer.repostories;
using entity.conti;

namespace dataacseslayer.entityframwork
{
    public class EFcontactRepository : IcenaricdalRepostory<cotact>, IcontactDal
    {
        public EFcontactRepository(context context) : base(context) { }
    }
}
