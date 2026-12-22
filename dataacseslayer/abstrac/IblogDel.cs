using entity.conti;

namespace dataacseslayer.abstrac
{
    public interface IblogDel : Icenericdal<blog>
    {
        // Kategori, yazar ve yorumlarla birlikte tüm bloglar (en yeni önce)
        List<blog> GetlistWithkataori();

        // Belirli bir yazarın blogları (kategori bilgisiyle)
        List<blog> GetlistWithkataoriwriter(int id);

        // Tek blog: kategori + yazar + yorumlarla
        blog? GetWithDetails(int id);
    }
}
