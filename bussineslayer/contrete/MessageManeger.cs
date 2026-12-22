using bussineslayer.Abstract;
using dataacseslayer.abstrac;
using entity.conti;

namespace bussineslayer.contrete
{
    public class MessageManeger : IMessageServis
    {
        public const int MaxLength = 2000;

        private readonly IMessageDal _messageDal;

        public MessageManeger(IMessageDal messageDal)
        {
            _messageDal = messageDal;
        }

        public Message Send(int senderId, int? receiverId, string content)
        {
            content = (content ?? string.Empty).Trim();
            if (content.Length == 0)
                throw new ArgumentException("Mesaj boş olamaz.");
            if (content.Length > MaxLength)
                content = content[..MaxLength];
            if (receiverId == senderId)
                throw new ArgumentException("Kendinize mesaj gönderemezsiniz.");

            var message = new Message
            {
                SenderID = senderId,
                ReceiverID = receiverId,
                Content = content,
                SentAt = DateTime.Now,
                IsRead = false
            };
            _messageDal.insert(message);
            return message;
        }

        public List<Message> GetConversation(int userId, int otherUserId, int take = 100) =>
            _messageDal.GetConversation(userId, otherUserId, take);

        public List<Message> GetGeneralRoom(int take = 100) => _messageDal.GetGeneralRoom(take);

        public List<Message> GetLatestInbox(int userId, int take = 5) => _messageDal.GetLatestInbox(userId, take);

        public Dictionary<int, int> GetUnreadCountsBySender(int userId) => _messageDal.GetUnreadCountsBySender(userId);

        public int GetUnreadCount(int userId) => _messageDal.count(x => x.ReceiverID == userId && !x.IsRead);

        public void MarkAsRead(int userId, int otherUserId) => _messageDal.MarkAsRead(userId, otherUserId);
    }
}
