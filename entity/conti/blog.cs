using System.ComponentModel.DataAnnotations;

namespace entity.conti
{
    public class blog
    {
        [Key]
        public int blogID { get; set; }

        public string title { get; set; } = string.Empty;

        public string? blogküçükresim { get; set; }

        public string blogbüyükresim { get; set; } = string.Empty;

        public string blogcontent { get; set; } = string.Empty;

        public DateTime creatdate { get; set; }

        // 1. bağlantı: kategori
        public int katagoriID { get; set; }
        public katagori? katagorı { get; set; }

        // 2. bağlantı: yazar
        public int yazarID { get; set; }
        public writer? writer { get; set; }

        // 3. bağlantı: yorumlar
        public List<comment> comments { get; set; } = new();
    }
}
