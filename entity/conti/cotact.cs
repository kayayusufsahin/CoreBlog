using System.ComponentModel.DataAnnotations;

namespace entity.conti
{
    public class cotact
    {
        [Key]
        public int contactID { get; set; }

        public string contactusername { get; set; } = string.Empty;

        public string contactmail { get; set; } = string.Empty;

        // Konu
        public string contactitle { get; set; } = string.Empty;

        // Mesaj içeriği
        public string? contactmessage { get; set; }

        public DateTime contactedate { get; set; }

        public bool contactstatus { get; set; }
    }
}
