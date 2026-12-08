const els = {
    connectionStatus: document.getElementById("connection-status"),
    roomSelect: document.getElementById("room-select"),
    joinRoomButton: document.getElementById("join-room-button"),
    leaveRoomButton: document.getElementById("leave-room-button"),
    currentRoomLabel: document.getElementById("current-room"),
    messageForm: document.getElementById("message-form"),
    messageInput: document.getElementById("message-input"),
    sendButton: document.getElementById("send-button"),
    messagesList: document.getElementById("messages-list"),
    roomUsersList: document.getElementById("room-users-list"),
    roomUsersCount: document.getElementById("room-users-count"),
    announcementBox: document.getElementById("site-announcement"),
    announcementTitle: document.getElementById("site-announcement-title"),
    announcementMessage: document.getElementById("site-announcement-message"),
    announcementClose: document.getElementById("dismiss-announcement"),
    privateChatToggle: document.getElementById("private-chat-toggle"),
    privateChatBadge: document.getElementById("private-chat-badge"),
    privateChatPanel: document.getElementById("private-chat-panel"),
    privateChatClose: document.getElementById("private-chat-close"),
    privateMessagesList: document.getElementById("private-messages-list"),
    privateMessageForm: document.getElementById("private-message-form"),
    privateUsernameInput: document.getElementById("private-username-input"),
    privateMessageInput: document.getElementById("private-message-input"),
    privateSendButton: document.getElementById("private-send-button"),
    pmNotif: document.getElementById("private-message-notification"),
    pmNotifSender: document.getElementById("pm-notif-sender"),
    pmNotifMessage: document.getElementById("pm-notif-message"),
    pmNotifOpen: document.getElementById("pm-notif-open"),
    pmNotifClose: document.getElementById("pm-notif-close")
};

let announcementLeaving = false;
let privateChatOpen = false;
let unreadCount = 0;
let pendingPrivateSend = null;

if (els.announcementClose) {
    els.announcementClose.addEventListener("click", dismissAnnouncement);
}

if (els.privateChatToggle) {
    els.privateChatToggle.addEventListener("click", togglePrivateChatPanel);
}

if (els.privateChatClose) {
    els.privateChatClose.addEventListener("click", closePrivateChatPanel);
}

if (els.pmNotif) {
    els.pmNotif.addEventListener("click", (event) => {
        if (event.target.closest(".pm-notif-close")) return;
        const sender = els.pmNotif.dataset.sender;
        hidePrivateMessageNotification();
        openPrivateChatPanel(sender);
    });
}

if (els.pmNotifClose) {
    els.pmNotifClose.addEventListener("click", (event) => {
        event.stopPropagation();
        hidePrivateMessageNotification();
    });
}

document.addEventListener("keydown", (event) => {
    if (event.key === "Escape" && privateChatOpen) {
        closePrivateChatPanel();
    }
});

export function connected() {
    els.connectionStatus.className = "connected";
    els.connectionStatus.textContent = "متصل";
    els.joinRoomButton.disabled = false;
    if (els.privateSendButton) els.privateSendButton.disabled = false;
}

export function reconnecting() {
    els.connectionStatus.className = "reconnecting";
    els.connectionStatus.textContent = "در حال اتصال مجدد...";
    els.joinRoomButton.disabled = true;
    els.leaveRoomButton.disabled = true;
    els.sendButton.disabled = true;
    if (els.privateSendButton) els.privateSendButton.disabled = true;
}

export function disconnected(text = "اتصال برقرار نشد") {
    els.connectionStatus.className = "disconnected";
    els.connectionStatus.textContent = text;
    els.joinRoomButton.disabled = true;
    els.leaveRoomButton.disabled = true;
    els.sendButton.disabled = true;
    if (els.privateSendButton) els.privateSendButton.disabled = true;
}

export function enteredRoom() {
    els.currentRoomLabel.textContent =
        els.roomSelect.options[els.roomSelect.selectedIndex].text;
    els.leaveRoomButton.disabled = false;
    els.sendButton.disabled = false;
    els.messagesList.replaceChildren();
}

export function rejoinedRoom() {
    els.currentRoomLabel.textContent =
        els.roomSelect.options[els.roomSelect.selectedIndex].text;
    els.leaveRoomButton.disabled = false;
    els.sendButton.disabled = false;
}

export function leftRoom() {
    els.currentRoomLabel.textContent = "هیچ اتاقی انتخاب نشده";
    els.joinRoomButton.disabled = false;
    els.leaveRoomButton.disabled = true;
    els.sendButton.disabled = true;
    els.messagesList.replaceChildren();
    clearRoomUsers();
}

export function renderRoomUsers(usernames) {
    const list = els.roomUsersList;
    const count = els.roomUsersCount;
    if (!list || !count) return;

    const existing = new Map();
    list.querySelectorAll("li[data-user]").forEach(li => {
        existing.set(li.dataset.user, li);
    });

    const newSet = new Set(usernames);

    existing.forEach((el, name) => {
        if (!newSet.has(name)) {
            el.classList.add("user-leaving");
            el.addEventListener("animationend", () => el.remove(), { once: true });
            existing.delete(name);
        }
    });

    usernames.forEach((name, index) => {
        let li = existing.get(name);

        if (!li) {
            li = createUserItem(name);
            li.classList.add("user-entering");
            li.addEventListener("animationend",
                () => li.classList.remove("user-entering"),
                { once: true });
            list.appendChild(li);
        }

        li.style.setProperty("--i", index);
        li.style.order = index;
    });

    const prev = parseInt(count.textContent, 10) || 0;
    const next = usernames.length;
    count.textContent = next;

    if (prev !== next) {
        count.classList.remove("bump-up", "bump-down");
        void count.offsetWidth;
        count.classList.add(next > prev ? "bump-up" : "bump-down");
    }
}

export function clearRoomUsers() {
    if (els.roomUsersList) {
        els.roomUsersList.querySelectorAll("li[data-user]").forEach(li => li.remove());
    }
    if (els.roomUsersCount) {
        els.roomUsersCount.textContent = "0";
    }
}

function createUserItem(name) {
    const li = document.createElement("li");
    li.dataset.user = name;

    const avatar = document.createElement("span");
    avatar.className = "user-avatar";
    avatar.style.setProperty("--hue", hashHue(name));
    avatar.textContent = getInitials(name);

    const nameSpan = document.createElement("span");
    nameSpan.className = "user-name";
    nameSpan.textContent = name;

    li.append(avatar, nameSpan);
    return li;
}

function getInitials(name) {
    const parts = String(name || "").trim().split(/\s+/);
    if (parts.length === 0) return "?";
    if (parts.length === 1) return parts[0].charAt(0).toUpperCase();
    return (parts[0].charAt(0) + parts[parts.length - 1].charAt(0)).toUpperCase();
}

function hashHue(str) {
    let hash = 0;
    for (let i = 0; i < str.length; i++) {
        hash = str.charCodeAt(i) + ((hash << 5) - hash);
    }
    return Math.abs(hash) % 360;
}

export function getSelectedRoom() {
    return els.roomSelect.value;
}

export function getUsername() {
    return "";
}

export function getMessage() {
    return els.messageInput.value;
}

export function resetMessageInput() {
    els.messageInput.value = "";
    els.messageInput.focus();
}

export function renderMessage(username, message, sentAt) {
    const item = document.createElement("li");

    const usernameEl = document.createElement("strong");
    usernameEl.textContent = `${username}: `;

    const messageEl = document.createElement("span");
    messageEl.textContent = message;

    item.append(usernameEl, messageEl);

    if (sentAt) {
        const timeEl = document.createElement("small");
        timeEl.textContent = ` (${new Date(sentAt).toLocaleTimeString()})`;
        item.appendChild(timeEl);
    }

    els.messagesList.appendChild(item);
}

export function renderSystemMessage(message, type) {
    const item = document.createElement("li");
    item.className = `system-message system-message--${type}`;
    item.textContent = message;
    els.messagesList.appendChild(item);
}

export function onJoinClick(handler) {
    els.joinRoomButton.addEventListener("click", handler);
}

export function onLeaveClick(handler) {
    els.leaveRoomButton.addEventListener("click", handler);
}

export function onMessageSubmit(handler) {
    els.messageForm.addEventListener("submit", (event) => {
        event.preventDefault();
        handler();
    });
}

export function showAnnouncement(title, message) {
    if (!els.announcementBox || !els.announcementTitle || !els.announcementMessage) return;

    announcementLeaving = false;

    els.announcementTitle.textContent = title ?? "";
    els.announcementMessage.textContent = message ?? "";

    els.announcementBox.hidden = false;
    els.announcementBox.classList.remove("announcement-leaving");

    void els.announcementBox.offsetWidth;
    els.announcementBox.classList.add("announcement-visible", "announcement-entering");
}

function dismissAnnouncement() {
    if (!els.announcementBox || announcementLeaving) return;

    announcementLeaving = true;
    els.announcementBox.classList.remove("announcement-visible", "announcement-entering");
    els.announcementBox.classList.add("announcement-leaving");

    els.announcementBox.addEventListener("animationend", () => {
        els.announcementBox.hidden = true;
        els.announcementBox.classList.remove("announcement-leaving");
        announcementLeaving = false;
    }, { once: true });
}

export function togglePrivateChatPanel() {
    if (privateChatOpen) {
        closePrivateChatPanel();
    } else {
        openPrivateChatPanel();
    }
}

export function openPrivateChatPanel(prefillUsername) {
    if (!els.privateChatPanel) return;

    privateChatOpen = true;
    els.privateChatPanel.hidden = false;

    if (typeof prefillUsername === "string" && prefillUsername) {
        els.privateUsernameInput.value = prefillUsername;
        els.privateMessageInput.focus();
    } else {
        els.privateUsernameInput.focus();
    }

    clearUnreadCount();
}

export function closePrivateChatPanel() {
    if (!els.privateChatPanel) return;
    privateChatOpen = false;
    els.privateChatPanel.hidden = true;
}

export function isPrivateChatOpen() {
    return privateChatOpen;
}

export function getPrivateUsername() {
    return els.privateUsernameInput ? els.privateUsernameInput.value.trim() : "";
}

export function getPrivateMessage() {
    return els.privateMessageInput ? els.privateMessageInput.value : "";
}

export function onPrivateMessageSubmit(handler) {
    if (!els.privateMessageForm) return;
    els.privateMessageForm.addEventListener("submit", (event) => {
        event.preventDefault();
        handler();
    });
}

export function beginPrivateSend(receiverUsername, message) {
    pendingPrivateSend = { receiverUsername, message, cancelled: false };
}

export function commitPrivateSend() {
    if (!pendingPrivateSend) return;
    const pending = pendingPrivateSend;

    setTimeout(() => {
        if (pending.cancelled) {
            if (pendingPrivateSend === pending) pendingPrivateSend = null;
            return;
        }

        if (pendingPrivateSend === pending) pendingPrivateSend = null;

        appendPrivateBubble({
            receiverUsername: pending.receiverUsername,
            message: pending.message,
            isSelf: true
        });
        resetPrivateMessageInput();
    }, 200);
}

export function cancelPendingPrivateSend() {
    if (pendingPrivateSend) {
        pendingPrivateSend.cancelled = true;
        pendingPrivateSend = null;
    }
    removeLastSelfPrivateMessage();
}

export function receivePrivateMessage(senderUsername, message) {
    appendPrivateBubble({
        senderUsername,
        message,
        isSelf: false
    });

    if (!privateChatOpen) {
        incrementUnreadCount();
        showPrivateMessageNotification(senderUsername, message);
    }
}

function appendPrivateBubble({ senderUsername, receiverUsername, message, isSelf }) {
    if (!els.privateMessagesList) return;

    const li = document.createElement("li");
    li.className = "private-message " +
        (isSelf ? "private-message--self" : "private-message--other");

    const meta = document.createElement("div");
    meta.className = "private-message-meta";

    if (isSelf) {
        meta.textContent = `به: ${receiverUsername}`;
    } else {
        meta.textContent = `از: ${senderUsername}`;
    }

    const body = document.createElement("div");
    body.className = "private-message-body";
    body.textContent = message;

    li.append(meta, body);
    els.privateMessagesList.appendChild(li);
    els.privateMessagesList.scrollTop = els.privateMessagesList.scrollHeight;
}

function removeLastSelfPrivateMessage() {
    if (!els.privateMessagesList) return;
    const selfMessages = els.privateMessagesList.querySelectorAll(".private-message--self");
    if (selfMessages.length === 0) return;
    selfMessages[selfMessages.length - 1].remove();
}

function resetPrivateMessageInput() {
    if (!els.privateMessageInput) return;
    els.privateMessageInput.value = "";
    els.privateMessageInput.focus();
}

function incrementUnreadCount() {
    unreadCount++;
    if (!els.privateChatBadge) return;

    els.privateChatBadge.textContent = unreadCount;
    els.privateChatBadge.hidden = false;

    els.privateChatBadge.classList.remove("badge-bump");
    void els.privateChatBadge.offsetWidth;
    els.privateChatBadge.classList.add("badge-bump");
}

function clearUnreadCount() {
    unreadCount = 0;
    if (!els.privateChatBadge) return;
    els.privateChatBadge.hidden = true;
    els.privateChatBadge.textContent = "0";
}

function showPrivateMessageNotification(senderUsername, message) {
    if (!els.pmNotif || !els.pmNotifSender || !els.pmNotifMessage) return;

    els.pmNotif.dataset.sender = senderUsername ?? "";
    els.pmNotifSender.textContent = senderUsername ?? "کاربر";
    els.pmNotifMessage.textContent = message ?? "";

    const wasHidden = els.pmNotif.hidden;
    els.pmNotif.hidden = false;

    els.pmNotif.classList.remove("pm-notif-bump");
    void els.pmNotif.offsetWidth;
    els.pmNotif.classList.add(wasHidden ? "pm-notif-visible" : "pm-notif-bump");
}

export function hidePrivateMessageNotification() {
    if (!els.pmNotif || els.pmNotif.hidden) return;
    els.pmNotif.classList.remove("pm-notif-visible", "pm-notif-bump");
    els.pmNotif.hidden = true;
}