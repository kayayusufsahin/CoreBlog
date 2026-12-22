using dataacseslayer.abstrac;
using dataacseslayer.concreat;
using dataacseslayer.repostories;
using entity.conti;

namespace dataacseslayer.entityframwork
{
    public class EFaboutPepository : IcenaricdalRepostory<about>, IAboutdal
    {
        public EFaboutPepository(context context) : base(context) { }
    }
}
