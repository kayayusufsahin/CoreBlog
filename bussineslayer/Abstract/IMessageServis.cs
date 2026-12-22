using entity.conti;

namespace bussineslayer.Abstract
{
    public interface IMessageServis
    {
        Message Send(int senderId, int? receiverId, string content);

        List<Message> GetConversation(int userId, int otherUserId, int take = 100);

        List<Message> GetGeneralRoom(int take = 100);

        List<Message> GetLatestInbox(int userId, int take = 5);

        Dictionary<int, int> GetUnreadCountsBySender(int userId);

        int GetUnreadCount(int userId);

        void MarkAsRead(int userId, int otherUserId);
    }
}
