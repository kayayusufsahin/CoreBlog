using dataacseslayer.abstrac;
using dataacseslayer.concreat;
using dataacseslayer.repostories;
using entity.conti;

namespace dataacseslayer.entityframwork
{
    public class EFcommentRepository : IcenaricdalRepostory<comment>, IcommentDal
    {
        public EFcommentRepository(context context) : base(context) { }
    }
}
