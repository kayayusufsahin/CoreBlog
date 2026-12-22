using System.ComponentModel.DataAnnotations;

namespace BlogApidemo.dataAccsesslayer
{
    public class çalışan
    {
        [Key]
        public int ID { get; set; }

        public string Name { get; set; } = string.Empty;
    }
}
