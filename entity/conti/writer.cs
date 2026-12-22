using System.ComponentModel.DataAnnotations;

namespace entity.conti
{
    public class writer
    {
        [Key]
        public int yazarID { get; set; }

        public string yazarName { get; set; } = string.Empty;

        public string? writerabout { get; set; }

        public string? writeriamge { get; set; }

        // "true" = aktif, "false" = pasif (admin panelinden yönetilir)
        public string? writerstatuc { get; set; }

        public string writermail { get; set; } = string.Empty;

        // Şifre artık hash'lenmiş olarak saklanır (eski düz metin şifreler ilk girişte otomatik hash'lenir)
        public string writerpassword { get; set; } = string.Empty;

        // "Admin" veya "Writer"
        [MaxLength(20)]
        public string writerrole { get; set; } = Roles.Writer;

        public List<blog> blogs { get; set; } = new();
    }

    public static class Roles
    {
        public const string Admin = "Admin";
        public const string Writer = "Writer";
    }
}
