using dataacseslayer.abstrac;
using dataacseslayer.concreat;
using dataacseslayer.repostories;
using entity.conti;
using Microsoft.EntityFrameworkCore;

namespace dataacseslayer.entityframwork
{
    public class EFMessageRepository : IcenaricdalRepostory<Message>, IMessageDal
    {
        public EFMessageRepository(context context) : base(context) { }

        public List<Message> GetConversation(int userId, int otherUserId, int take)
        {
            return c.Messages
                .Include(x => x.Sender)
                .Where(x => (x.SenderID == userId && x.ReceiverID == otherUserId) ||
                            (x.SenderID == otherUserId && x.ReceiverID == userId))
                .OrderByDescending(x => x.SentAt)
                .Take(take)
                .AsNoTracking()
                .ToList()
                .OrderBy(x => x.SentAt)
                .ToList();
        }

        public List<Message> GetGeneralRoom(int take)
        {
            return c.Messages
                .Include(x => x.Sender)
                .Where(x => x.ReceiverID == null)
                .OrderByDescending(x => x.SentAt)
                .Take(take)
                .AsNoTracking()
                .ToList()
                .OrderBy(x => x.SentAt)
                .ToList();
        }

        public List<Message> GetLatestInbox(int userId, int take)
        {
            return c.Messages
                .Include(x => x.Sender)
                .Where(x => x.ReceiverID == userId)
                .OrderByDescending(x => x.SentAt)
                .Take(take)
                .AsNoTracking()
                .ToList();
        }

        public Dictionary<int, int> GetUnreadCountsBySender(int userId)
        {
            return c.Messages
                .Where(x => x.ReceiverID == userId && !x.IsRead)
                .GroupBy(x => x.SenderID)
                .Select(g => new { g.Key, Count = g.Count() })
                .ToDictionary(x => x.Key, x => x.Count);
        }

        public int MarkAsRead(int userId, int otherUserId)
        {
            return c.Messages
                .Where(x => x.ReceiverID == userId && x.SenderID == otherUserId && !x.IsRead)
                .ExecuteUpdate(s => s.SetProperty(x => x.IsRead, true));
        }
    }
}
