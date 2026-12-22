using dataacseslayer.abstrac;
using dataacseslayer.concreat;
using dataacseslayer.repostories;
using entity.conti;

namespace dataacseslayer.entityframwork
{
    public class EFkataogriRepository : IcenaricdalRepostory<katagori>, IkatagoriDel
    {
        public EFkataogriRepository(context context) : base(context) { }
    }
}
