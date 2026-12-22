using bussineslayer.Abstract;
using dataacseslayer.abstrac;
using entity.conti;

namespace bussineslayer.contrete
{
    public class BlogManeger : Iblogservis
    {
        private readonly IblogDel _blogDel;

        public BlogManeger(IblogDel blogDel)
        {
            _blogDel = blogDel;
        }

        public List<blog> getbloglistWithKataogri() => _blogDel.GetlistWithkataori();

        public List<blog> GetBloglistWithKatagoriByWriter(int id) => _blogDel.GetlistWithkataoriwriter(id);

        public blog? GetBlogWithDetails(int id) => _blogDel.GetWithDetails(id);

        public blog? TgetbyID(int id) => _blogDel.getById(id);

        public List<blog> GETLİST() => _blogDel.getlisrall();

        // Son eklenen bloglar (eskiden ilk 3 kayıt geliyordu, artık tarihe göre en yeniler)
        public List<blog> getlastblogs(int count) =>
            _blogDel.GetlistWithkataori().Take(count).ToList();

        public List<blog> GetBloglistbyWriter(int id) =>
            _blogDel.getlisral(x => x.yazarID == id).OrderByDescending(x => x.creatdate).ToList();

        public int Count() => _blogDel.count();

        public void Tadd(blog t) => _blogDel.insert(t);

        public void Tdelete(blog t) => _blogDel.delete(t);

        public void Tupdate(blog t) => _blogDel.update(t);
    }
}
