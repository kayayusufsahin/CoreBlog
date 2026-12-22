using System.ComponentModel.DataAnnotations;

namespace entity.conti
{
    public class about
    {
        [Key]
        public int aboutID { get; set; }

        public string? aboutdetails1 { get; set; }

        public string? aboutdetails2 { get; set; }
    }
}
