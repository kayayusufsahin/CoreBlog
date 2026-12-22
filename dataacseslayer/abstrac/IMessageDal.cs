using entity.conti;

namespace dataacseslayer.abstrac
{
    public interface IMessageDal : Icenericdal<Message>
    {
        List<Message> GetConversation(int userId, int otherUserId, int take);

        List<Message> GetGeneralRoom(int take);

        List<Message> GetLatestInbox(int userId, int take);

        Dictionary<int, int> GetUnreadCountsBySender(int userId);

        int MarkAsRead(int userId, int otherUserId);
    }
}
