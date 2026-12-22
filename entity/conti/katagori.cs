using System.ComponentModel.DataAnnotations;

namespace entity.conti
{
    public class katagori
    {
        [Key]
        public int katagoriID { get; set; }

        public string katagoriName { get; set; } = string.Empty;

        public string? katagoriDescription { get; set; }

        public bool katagoristatus { get; set; } = true;

        public List<blog> Blogs { get; set; } = new();
    }
}
