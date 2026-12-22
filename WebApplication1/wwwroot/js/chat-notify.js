// Panel sayfalarında (sohbet sayfası hariç) yeni özel mesaj geldiğinde küçük bir bildirim gösterir.
(function () {
    "use strict";
    if (typeof signalR === "undefined") return;

    const me = parseInt(document.body.dataset.userId || "0", 10);
    if (!me) return;

    const connection = new signalR.HubConnectionBuilder()
        .withUrl("/chatHub")
        .withAutomaticReconnect()
        .build();

    function toast(m) {
        let box = document.getElementById("chat-toasts");
        if (!box) {
            box = document.createElement("div");
            box.id = "chat-toasts";
            document.body.appendChild(box);
        }
        const a = document.createElement("a");
        a.className = "chat-toast";
        a.href = "/Chat/Index?userId=" + m.senderId;

        const strong = document.createElement("strong");
        strong.textContent = m.senderName;
        const p = document.createElement("div");
        p.textContent = m.content.length > 90 ? m.content.slice(0, 90) + "…" : m.content;
        a.appendChild(strong);
        a.appendChild(p);
        box.appendChild(a);
        setTimeout(() => a.remove(), 6000);
    }

    connection.on("ReceivePrivate", (m) => {
        if (m.senderId === me) return;
        document.querySelectorAll(".js-unread-dot").forEach(el => el.style.display = "");
        document.querySelectorAll(".js-unread-count").forEach(el => {
            el.textContent = (parseInt(el.textContent, 10) || 0) + 1;
        });
        toast(m);
    });

    connection.start().catch(() => { /* sessizce geç */ });
})();
