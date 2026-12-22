using System.ComponentModel.DataAnnotations;

namespace entity.conti
{
    public class comment
    {
        [Key]
        public int commentID { get; set; }

        public string commentuserName { get; set; } = string.Empty;

        public string? commenttitle { get; set; }

        public string commentcontent { get; set; } = string.Empty;

        public DateTime commentDate { get; set; }

        // "true" = yayında, "false" = gizli
        public string commentstatus { get; set; } = "true";

        public int blogID { get; set; }
        public blog? blogs { get; set; }
    }
}
