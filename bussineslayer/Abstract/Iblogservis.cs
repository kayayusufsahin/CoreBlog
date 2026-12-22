using entity.conti;

namespace bussineslayer.Abstract
{
    public interface Iblogservis : IGenericservis<blog>
    {
        // Kategori + yazar + yorum bilgisiyle tüm bloglar (en yeni önce)
        List<blog> getbloglistWithKataogri();

        // Yazar paneli: yazarın kendi blogları
        List<blog> GetBloglistbyWriter(int id);

        // Yazarın bloglarını kategori bilgisiyle getirir
        List<blog> GetBloglistWithKatagoriByWriter(int id);

        // Blog detay sayfası
        blog? GetBlogWithDetails(int id);

        // Son eklenen N blog
        List<blog> getlastblogs(int count);

        int Count();
    }
}
