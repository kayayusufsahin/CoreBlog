using bussineslayer.Abstract;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Infrastructure;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    /// <summary>
    /// Sohbet sayfası. Mesajlar SignalR (Hubs/ChatHub.cs) ile gerçek zamanlı iletilir,
    /// bu controller sadece sayfayı ve geçmiş mesajları sağlar.
    /// </summary>
    public class ChatController : Controller
    {
        private readonly IMessageServis _messages;
        private readonly IwriterServis _writers;
        private readonly OnlineUserTracker _online;

        public ChatController(IMessageServis messages, IwriterServis writers, OnlineUserTracker online)
        {
            _messages = messages;
            _writers = writers;
            _online = online;
        }

        public IActionResult Index(int? userId)
        {
            var me = User.GetUserId();
            var unread = _messages.GetUnreadCountsBySender(me);

            var contacts = _writers.GETLİST()
                .Where(w => w.yazarID != me && AuthHelper.IsActive(w))
                .Select(w => new ChatContactViewModel
                {
                    Id = w.yazarID,
                    Name = w.yazarName,
                    Image = TextHelper.Avatar(w.writeriamge),
                    Role = w.writerrole,
                    IsOnline = _online.IsOnline(w.yazarID),
                    Unread = unread.TryGetValue(w.yazarID, out var n) ? n : 0
                })
                .OrderByDescending(c => c.Unread)
                .ThenByDescending(c => c.IsOnline)
                .ThenBy(c => c.Name)
                .ToList();

            var model = new ChatIndexViewModel
            {
                CurrentUserId = me,
                CurrentUserName = User.GetDisplayName(),
                Contacts = contacts,
                SelectedUserId = userId.HasValue && contacts.Any(c => c.Id == userId) ? userId : null
            };

            // Admin kendi panel layout'unda görsün
            ViewBag.Layout = User.IsInRole(entity.conti.Roles.Admin) && Request.Query["panel"] == "admin"
                ? "~/Views/Shared/admin.cshtml"
                : "~/Views/Shared/writerpanel.cshtml";

            return View(model);
        }

        /// <summary>Mesaj geçmişi (JSON). userId boşsa Genel Sohbet odası.</summary>
        [HttpGet]
        public IActionResult History(int? userId)
        {
            var me = User.GetUserId();
            var list = userId.HasValue
                ? _messages.GetConversation(me, userId.Value)
                : _messages.GetGeneralRoom();

            if (userId.HasValue)
                _messages.MarkAsRead(me, userId.Value);

            return Json(list.Select(m => new
            {
                id = m.MessageID,
                senderId = m.SenderID,
                senderName = m.Sender?.yazarName ?? "?",
                senderImage = TextHelper.Avatar(m.Sender?.writeriamge),
                receiverId = m.ReceiverID,
                content = m.Content,
                sentAt = m.SentAt.ToString("o"),
                isRead = m.IsRead
            }));
        }

        [HttpGet]
        public IActionResult UnreadCount()
        {
            return Json(new { count = _messages.GetUnreadCount(User.GetUserId()) });
        }
    }
}
