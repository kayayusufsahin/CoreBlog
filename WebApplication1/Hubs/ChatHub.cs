using bussineslayer.Abstract;
using entity.conti;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using WebApplication1.Infrastructure;

namespace WebApplication1.Hubs
{
    /// <summary>
    /// Gerçek zamanlı sohbet hub'ı.
    ///  - Özel mesaj: SendPrivate(alıcıId, metin) -> sadece gönderen ve alıcı görür
    ///  - Genel oda:  SendGeneral(metin)          -> tüm giriş yapmış kullanıcılar görür
    /// SignalR kullanıcıyı ClaimTypes.NameIdentifier (= yazarID) ile tanır.
    /// </summary>
    [Authorize]
    public class ChatHub : Hub
    {
        public const string GeneralGroup = "genel";

        private readonly IMessageServis _messages;
        private readonly IwriterServis _writers;
        private readonly OnlineUserTracker _online;

        public ChatHub(IMessageServis messages, IwriterServis writers, OnlineUserTracker online)
        {
            _messages = messages;
            _writers = writers;
            _online = online;
        }

        private int CurrentUserId => Context.User.GetUserId();

        public override async Task OnConnectedAsync()
        {
            var userId = CurrentUserId;
            await Groups.AddToGroupAsync(Context.ConnectionId, GeneralGroup);
            if (userId > 0 && _online.Connected(userId))
            {
                await Clients.Others.SendAsync("UserOnline", userId);
            }
            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            var userId = CurrentUserId;
            if (userId > 0 && _online.Disconnected(userId))
            {
                await Clients.Others.SendAsync("UserOffline", userId);
            }
            await base.OnDisconnectedAsync(exception);
        }

        public IReadOnlyCollection<int> GetOnlineUsers() => _online.OnlineUserIds;

        public async Task SendPrivate(int receiverId, string content)
        {
            var senderId = CurrentUserId;
            var receiver = _writers.TgetbyID(receiverId);
            if (senderId == 0 || receiver == null || !AuthHelper.IsActive(receiver))
                throw new HubException("Alıcı bulunamadı.");
            if (string.IsNullOrWhiteSpace(content))
                return;

            Message msg;
            try
            {
                msg = _messages.Send(senderId, receiverId, content);
            }
            catch (ArgumentException ex)
            {
                throw new HubException(ex.Message);
            }

            var dto = ToDto(msg);
            await Clients.Users(senderId.ToString(), receiverId.ToString()).SendAsync("ReceivePrivate", dto);
        }

        public async Task SendGeneral(string content)
        {
            var senderId = CurrentUserId;
            if (senderId == 0 || string.IsNullOrWhiteSpace(content))
                return;

            var msg = _messages.Send(senderId, null, content);
            await Clients.Group(GeneralGroup).SendAsync("ReceiveGeneral", ToDto(msg));
        }

        public async Task MarkRead(int otherUserId)
        {
            var userId = CurrentUserId;
            if (userId == 0) return;
            _messages.MarkAsRead(userId, otherUserId);
            // Karşı tarafa "okundu" bilgisini gönder
            await Clients.User(otherUserId.ToString()).SendAsync("MessagesRead", userId);
        }

        public async Task Typing(int receiverId)
        {
            var userId = CurrentUserId;
            if (userId == 0 || receiverId == userId) return;
            await Clients.User(receiverId.ToString()).SendAsync("UserTyping", userId);
        }

        private object ToDto(Message m)
        {
            return new
            {
                id = m.MessageID,
                senderId = m.SenderID,
                senderName = Context.User.GetDisplayName(),
                senderImage = Context.User.GetImage() ?? TextHelper.Avatar(null),
                receiverId = m.ReceiverID,
                content = m.Content,
                sentAt = m.SentAt.ToString("o"),
                isRead = m.IsRead
            };
        }
    }
}
