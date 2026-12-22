using System.ComponentModel.DataAnnotations;

namespace entity.conti
{
    public class Newsletter
    {
        [Key]
        public int mailID { get; set; }

        public string mail { get; set; } = string.Empty;

        public bool mailstatus { get; set; }
    }
}
