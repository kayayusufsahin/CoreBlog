// Gerçek zamanlı sohbet istemcisi (SignalR) - Hubs/ChatHub.cs ile konuşur.
(function () {
    "use strict";

    const app = document.getElementById("chat-app");
    if (!app || typeof signalR === "undefined") return;

    const me = parseInt(app.dataset.userId, 10);
    const els = {
        contacts: document.getElementById("chat-contacts"),
        messages: document.getElementById("chat-messages"),
        form: document.getElementById("chat-form"),
        input: document.getElementById("chat-input"),
        send: document.getElementById("chat-send"),
        typing: document.getElementById("chat-typing"),
        conn: document.getElementById("chat-conn"),
        headName: document.getElementById("chat-head-name"),
        headStatus: document.getElementById("chat-head-status"),
        headImg: document.getElementById("chat-head-img"),
        headGroup: document.getElementById("chat-head-group"),
        search: document.getElementById("chat-search"),
        back: document.getElementById("chat-back")
    };

    let current = null;          // null = Genel Sohbet, sayı = karşı kullanıcının ID'si
    let typingTimer = null;
    let lastTypingSent = 0;
    let lastDay = null;

    // ------------------------------------------------------------------ yardımcılar
    const contactEl = (id) => els.contacts.querySelector(`.chat-contact[data-id="${id === null ? "" : id}"]`);
    const badgeEl = (id) => els.contacts.querySelector(`[data-badge="${id === null ? "" : id}"]`);

    function formatTime(iso) {
        const d = new Date(iso);
        return d.toLocaleTimeString("tr-TR", { hour: "2-digit", minute: "2-digit" });
    }

    function formatDay(iso) {
        const d = new Date(iso);
        const today = new Date();
        const yesterday = new Date(); yesterday.setDate(today.getDate() - 1);
        if (d.toDateString() === today.toDateString()) return "Bugün";
        if (d.toDateString() === yesterday.toDateString()) return "Dün";
        return d.toLocaleDateString("tr-TR", { day: "numeric", month: "long", year: "numeric" });
    }

    function setConn(text, cls) {
        els.conn.textContent = text;
        els.conn.className = "chat-conn " + (cls || "");
    }

    function setBadge(id, count) {
        const b = badgeEl(id);
        if (!b) return;
        b.textContent = count;
        b.style.display = count > 0 ? "" : "none";
    }

    function bumpBadge(id) {
        const b = badgeEl(id);
        if (!b) return;
        setBadge(id, (parseInt(b.textContent, 10) || 0) + 1);
    }

    function moveToTop(id) {
        const el = contactEl(id);
        const general = contactEl(null);
        if (el && general && el !== general) general.after(el);
    }

    function setOnline(id, online) {
        const dot = els.contacts.querySelector(`[data-dot="${id}"]`);
        if (dot) dot.classList.toggle("online", online);
        const st = els.contacts.querySelector(`[data-status="${id}"]`);
        if (st) st.textContent = online ? "çevrimiçi" : "çevrimdışı";
        if (current === id) els.headStatus.textContent = online ? "çevrimiçi" : "çevrimdışı";
    }

    function scrollBottom() {
        els.messages.scrollTop = els.messages.scrollHeight;
    }

    // ------------------------------------------------------------------ mesaj çizimi
    function appendMessage(m) {
        const placeholder = els.messages.querySelector(".chat-placeholder");
        if (placeholder) placeholder.remove();

        const day = formatDay(m.sentAt);
        if (day !== lastDay) {
            const sep = document.createElement("div");
            sep.className = "chat-day";
            sep.textContent = day;
            els.messages.appendChild(sep);
            lastDay = day;
        }

        const mine = m.senderId === me;
        const row = document.createElement("div");
        row.className = "chat-row " + (mine ? "mine" : "theirs");
        row.dataset.id = m.id;

        if (!mine && current === null) {
            const img = document.createElement("img");
            img.className = "chat-avatar small";
            img.src = m.senderImage;
            img.alt = "";
            row.appendChild(img);
        }

        const bubble = document.createElement("div");
        bubble.className = "chat-bubble";

        if (!mine && current === null) {
            const name = document.createElement("div");
            name.className = "chat-sender";
            name.textContent = m.senderName;
            bubble.appendChild(name);
        }

        const text = document.createElement("div");
        text.className = "chat-text";
        text.textContent = m.content;           // XSS'e karşı textContent kullanılıyor
        bubble.appendChild(text);

        const meta = document.createElement("div");
        meta.className = "chat-meta";
        meta.textContent = formatTime(m.sentAt);
        if (mine && current !== null) {
            const tick = document.createElement("span");
            tick.className = "chat-tick" + (m.isRead ? " read" : "");
            tick.textContent = m.isRead ? " ✓✓" : " ✓";
            meta.appendChild(tick);
        }
        bubble.appendChild(meta);

        row.appendChild(bubble);
        els.messages.appendChild(row);
    }

    function renderHistory(list) {
        els.messages.innerHTML = "";
        lastDay = null;
        if (!list.length) {
            const p = document.createElement("div");
            p.className = "chat-placeholder";
            p.textContent = current === null
                ? "Genel sohbette henüz mesaj yok. İlk mesajı siz yazın!"
                : "Henüz mesaj yok. Bir merhaba ile başlayın 👋";
            els.messages.appendChild(p);
        }
        list.forEach(appendMessage);
        scrollBottom();
    }

    // ------------------------------------------------------------------ sohbet seçimi
    async function select(id) {
        current = id;
        els.contacts.querySelectorAll(".chat-contact").forEach(li => li.classList.remove("active"));
        const li = contactEl(id);
        if (li) li.classList.add("active");
        app.classList.add("show-conversation");
        els.typing.classList.remove("visible");

        if (id === null) {
            els.headName.textContent = "Genel Sohbet";
            els.headStatus.textContent = "Tüm kullanıcılar";
            els.headImg.style.display = "none";
            els.headGroup.style.display = "";
        } else {
            els.headName.textContent = li ? li.dataset.name : "";
            const dot = els.contacts.querySelector(`[data-dot="${id}"]`);
            els.headStatus.textContent = dot && dot.classList.contains("online") ? "çevrimiçi" : "çevrimdışı";
            els.headImg.src = li ? li.dataset.image : "";
            els.headImg.style.display = "";
            els.headGroup.style.display = "none";
        }

        const url = new URL(window.location.href);
        if (id === null) url.searchParams.delete("userId"); else url.searchParams.set("userId", id);
        window.history.replaceState(null, "", url);

        els.messages.innerHTML = '<div class="chat-placeholder">Mesajlar yükleniyor…</div>';
        try {
            const res = await fetch("/Chat/History" + (id === null ? "" : "?userId=" + id), {
                headers: { "Accept": "application/json" },
                credentials: "same-origin"
            });
            if (!res.ok) throw new Error(res.status);
            const list = await res.json();
            if (current !== id) return; // bu arada başka sohbete geçildiyse
            renderHistory(list);
            setBadge(id, 0);
            if (id !== null && connection.state === signalR.HubConnectionState.Connected) {
                connection.invoke("MarkRead", id).catch(() => { });
            }
        } catch (e) {
            els.messages.innerHTML = '<div class="chat-placeholder">Mesajlar yüklenemedi.</div>';
        }
        els.input.focus();
    }

    // ------------------------------------------------------------------ SignalR
    const connection = new signalR.HubConnectionBuilder()
        .withUrl("/chatHub")
        .withAutomaticReconnect()
        .build();

    connection.on("ReceivePrivate", (m) => {
        const other = m.senderId === me ? m.receiverId : m.senderId;
        if (current === other) {
            appendMessage(m);
            scrollBottom();
            if (m.senderId !== me) {
                els.typing.classList.remove("visible");
                connection.invoke("MarkRead", other).catch(() => { });
            }
        } else if (m.senderId !== me) {
            bumpBadge(other);
            moveToTop(other);
            notify(m.senderName, m.content);
        }
    });

    connection.on("ReceiveGeneral", (m) => {
        if (current === null) {
            appendMessage(m);
            scrollBottom();
        } else if (m.senderId !== me) {
            bumpBadge(null);
        }
    });

    connection.on("MessagesRead", (readerId) => {
        if (current !== readerId) return;
        els.messages.querySelectorAll(".chat-row.mine .chat-tick").forEach(t => {
            t.classList.add("read");
            t.textContent = " ✓✓";
        });
    });

    connection.on("UserTyping", (userId) => {
        if (current !== userId) return;
        els.typing.classList.add("visible");
        clearTimeout(typingTimer);
        typingTimer = setTimeout(() => els.typing.classList.remove("visible"), 2500);
    });

    connection.on("UserOnline", (id) => setOnline(id, true));
    connection.on("UserOffline", (id) => setOnline(id, false));

    connection.onreconnecting(() => { setConn("yeniden bağlanıyor…", "warn"); toggleInput(false); });
    connection.onreconnected(() => { setConn("bağlı", "ok"); toggleInput(true); select(current); });
    connection.onclose(() => { setConn("bağlantı koptu", "err"); toggleInput(false); });

    function toggleInput(enabled) {
        els.input.disabled = !enabled;
        els.send.disabled = !enabled;
    }

    async function start() {
        try {
            await connection.start();
            setConn("bağlı", "ok");
            toggleInput(true);
            const online = await connection.invoke("GetOnlineUsers");
            online.forEach(id => { if (id !== me) setOnline(id, true); });
        } catch (e) {
            setConn("bağlanılamadı, tekrar deneniyor…", "err");
            setTimeout(start, 4000);
        }
    }

    // ------------------------------------------------------------------ gönderme
    async function sendMessage() {
        const text = els.input.value.trim();
        if (!text) return;
        els.input.value = "";
        autoSize();
        try {
            if (current === null) await connection.invoke("SendGeneral", text);
            else await connection.invoke("SendPrivate", current, text);
        } catch (e) {
            els.input.value = text;
            alert("Mesaj gönderilemedi: " + (e && e.message ? e.message.replace(/^.*HubException: /, "") : "bilinmeyen hata"));
        }
    }

    function autoSize() {
        els.input.style.height = "auto";
        els.input.style.height = Math.min(els.input.scrollHeight, 140) + "px";
    }

    els.form.addEventListener("submit", (e) => { e.preventDefault(); sendMessage(); });

    els.input.addEventListener("keydown", (e) => {
        if (e.key === "Enter" && !e.shiftKey) {
            e.preventDefault();
            sendMessage();
        }
    });

    els.input.addEventListener("input", () => {
        autoSize();
        const now = Date.now();
        if (current !== null && now - lastTypingSent > 1500 && connection.state === signalR.HubConnectionState.Connected) {
            lastTypingSent = now;
            connection.invoke("Typing", current).catch(() => { });
        }
    });

    // ------------------------------------------------------------------ kişi listesi
    els.contacts.addEventListener("click", (e) => {
        const li = e.target.closest(".chat-contact");
        if (!li) return;
        select(li.dataset.id === "" ? null : parseInt(li.dataset.id, 10));
    });

    els.search.addEventListener("input", () => {
        const q = els.search.value.trim().toLocaleLowerCase("tr-TR");
        els.contacts.querySelectorAll(".chat-contact").forEach(li => {
            const name = (li.dataset.name || "").toLocaleLowerCase("tr-TR");
            li.style.display = !q || name.includes(q) ? "" : "none";
        });
    });

    els.back.addEventListener("click", () => app.classList.remove("show-conversation"));

    // ------------------------------------------------------------------ tarayıcı bildirimi
    function notify(title, body) {
        if (!("Notification" in window) || document.hasFocus()) return;
        if (Notification.permission === "granted") {
            new Notification(title, { body: body.length > 80 ? body.slice(0, 80) + "…" : body });
        }
    }
    if ("Notification" in window && Notification.permission === "default") {
        els.input.addEventListener("focus", () => Notification.requestPermission(), { once: true });
    }

    // ------------------------------------------------------------------ başlat
    const selected = app.dataset.selected ? parseInt(app.dataset.selected, 10) : null;
    start().then(() => select(selected));
})();
