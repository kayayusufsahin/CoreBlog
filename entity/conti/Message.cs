using System.ComponentModel.DataAnnotations;

namespace entity.conti
{
    /// <summary>
    /// Sohbet mesajı. ReceiverID null ise mesaj "Genel Sohbet" odasına gönderilmiştir,
    /// dolu ise iki kullanıcı arasındaki özel mesajdır.
    /// </summary>
    public class Message
    {
        [Key]
        public int MessageID { get; set; }

        public int SenderID { get; set; }
        public writer? Sender { get; set; }

        public int? ReceiverID { get; set; }
        public writer? Receiver { get; set; }

        [MaxLength(2000)]
        public string Content { get; set; } = string.Empty;

        public DateTime SentAt { get; set; }

        public bool IsRead { get; set; }
    }
}
