using dataacseslayer.abstrac;
using dataacseslayer.concreat;
using dataacseslayer.repostories;
using entity.conti;

namespace dataacseslayer.entityframwork
{
    public class EFnewsletterRepository : IcenaricdalRepostory<Newsletter>, InewsLetterdal
    {
        public EFnewsletterRepository(context context) : base(context) { }
    }
}
