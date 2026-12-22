using dataacseslayer.abstrac;
using dataacseslayer.concreat;
using dataacseslayer.repostories;
using entity.conti;
using Microsoft.EntityFrameworkCore;

namespace dataacseslayer.entityframwork
{
    public class EFblogRepository : IcenaricdalRepostory<blog>, IblogDel
    {
        public EFblogRepository(context context) : base(context) { }

        public List<blog> GetlistWithkataori()
        {
            return c.blogs
                .Include(x => x.katagorı)
                .Include(x => x.writer)
                .Include(x => x.comments)
                .AsNoTracking()
                .OrderByDescending(x => x.creatdate)
                .ToList();
        }

        public List<blog> GetlistWithkataoriwriter(int id)
        {
            return c.blogs
                .Include(x => x.katagorı)
                .Include(x => x.comments)
                .Where(x => x.yazarID == id)
                .AsNoTracking()
                .OrderByDescending(x => x.creatdate)
                .ToList();
        }

        public blog? GetWithDetails(int id)
        {
            return c.blogs
                .Include(x => x.katagorı)
                .Include(x => x.writer)
                .Include(x => x.comments)
                .AsNoTracking()
                .FirstOrDefault(x => x.blogID == id);
        }
    }
}
