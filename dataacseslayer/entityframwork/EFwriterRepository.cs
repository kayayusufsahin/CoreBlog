using dataacseslayer.abstrac;
using dataacseslayer.concreat;
using dataacseslayer.repostories;
using entity.conti;

namespace dataacseslayer.entityframwork
{
    public class EFwriterRepository : IcenaricdalRepostory<writer>, IwriterDal
    {
        public EFwriterRepository(context context) : base(context) { }
    }
}
