import { showError, showSuccess, showWarning } from "./toast.js";
import * as ui from "./ui.js";

const connection = new signalR.HubConnectionBuilder()
    .withUrl("/chatHub")
    .withAutomaticReconnect()
    .build();

let currentRoom = null;

connection.on("ReceiveMessage", handleMessage);
connection.on("UserJoined", handleUserJoined);
connection.on("UserLeft", handleUserLeft);
connection.on("UpdateRoomUsers", handleRoomUsers);
connection.on("ReceiveSiteAnnouncement", handleSiteAnnouncement);
connection.on("ReceivePrivateMessage", handlePrivateMessage);
connection.on("ShowError", handleShowError);

connection.onreconnecting(handleReconnecting);
connection.onreconnected(handleReconnected);
connection.onclose(handleClosed);

ui.onJoinClick(joinRoom);
ui.onLeaveClick(leaveRoom);
ui.onMessageSubmit(sendMessage);
ui.onPrivateMessageSubmit(sendPrivateMessage);

startConnection();

async function startConnection() {
    try {
        await connection.start();
        ui.connected();
    }
    catch (error) {
        console.error(error);
        ui.disconnected();
    }
}

async function joinRoom() {
    const room = ui.getSelectedRoom();
    try {
        const succeeded = await connection.invoke("JoinRoom", room);

        if (!succeeded) {
            showError("ورود به اتاق انجام نشد.");
            return;
        }

        currentRoom = room;
        ui.enteredRoom();
    }
    catch (error) {
        console.error(error);
        showError("ورود به اتاق با خطا مواجه شد.");
    }
}

async function leaveRoom() {
    try {
        const succeeded = await connection.invoke("LeaveRoom");

        if (!succeeded) {
            showError("در حال حاضر عضو اتاقی نیستید.");
            return;
        }

        currentRoom = null;
        ui.leftRoom();
    }
    catch (error) {
        console.error(error);
        showError("خروج از اتاق با خطا مواجه شد.");
    }
}

async function sendMessage() {
    if (!currentRoom) {
        showError("ابتدا وارد یک اتاق شوید.");
        return;
    }

    try {
        const succeeded = await connection.invoke(
            "SendMessage",
            ui.getMessage()
        );

        if (!succeeded) {
            showError("پیام ارسال نشد.");
            return;
        }

        ui.resetMessageInput();
    }
    catch (error) {
        console.error(error);
        showError("ارسال پیام با خطا مواجه شد.");
    }
}

function handleMessage(room, username, message, sentAt) {
    if (room !== currentRoom) return;
    ui.renderMessage(username, message, sentAt);
}

function handleUserJoined(room, username) {
    if (room !== currentRoom) return;
    ui.renderSystemMessage(`${username} وارد اتاق شد.`, "joined");
}

function handleUserLeft(room, username) {
    if (room !== currentRoom) return;
    ui.renderSystemMessage(`${username} از اتاق خارج شد.`, "left");
}
function handleReconnecting() {
    ui.reconnecting();
    ui.renderSystemMessage("ارتباط قطع شد؛ در حال تلاش برای اتصال مجدد...", "warning");
    showWarning("ارتباط با سرور قطع شد؛ در حال اتصال مجدد...");
}

async function handleReconnected() {
    ui.connected();


    if (!currentRoom) {
        showSuccess("اتصال مجدد برقرار شد.");
        return;
    }

    try {
        const succeeded = await connection.invoke(
            "JoinRoom",
            currentRoom
        );

        if (!succeeded) {
            resetRoomState();
            showError("اتصال برقرار شد، اما ورود مجدد به اتاق ناموفق بود.");
            return;
        }

        ui.rejoinedRoom();
        ui.renderSystemMessage("اتصال مجدد برقرار شد و دوباره به اتاق برگشتید.", "joined");
        showSuccess("اتصال مجدد برقرار شد و دوباره به اتاق برگشتید.");
    }
    catch (error) {
        console.error(error);
        resetRoomState();
        showError("اتصال برقرار شد، اما بازگشت به اتاق با خطا مواجه شد.");
    }
}

async function sendPrivateMessage() {
    const receiverUsername = ui.getPrivateUsername();
    const message = ui.getPrivateMessage();

    if (!receiverUsername) {
        showError("نام کاربری گیرنده را وارد کنید.");
        return;
    }

    if (!message || !message.trim()) {
        return;
    }

    ui.beginPrivateSend(receiverUsername, message);

    try {
        const result = await connection.invoke(
            "SendPrivateMessage",
            receiverUsername,
            message
        );

        ui.commitPrivateSend();
    }
    catch (error) {
        console.error(error);
        ui.cancelPendingPrivateSend();
        showError("ارسال پیام خصوصی با خطا مواجه شد.");
    }
}

function resetRoomState() {
    currentRoom = null;
    ui.leftRoom();
}
function handleClosed() {
    ui.disconnected("اتصال قطع شد");
    ui.renderSystemMessage("اتصال برقرار نشد. برای شروع دوباره صفحه را تازه‌سازی کنید.", "warning");
    showError("اتصال قطع شد. برای شروع دوباره صفحه را تازه‌سازی کنید.");
}

function handleRoomUsers(usernames) {
    ui.renderRoomUsers(usernames);
}


function handleSiteAnnouncement(title, message) {
    ui.showAnnouncement(title, message);
}

function handlePrivateMessage(senderUsername, message) {
    ui.receivePrivateMessage(senderUsername, message);
}

function handleShowError(message) {
    ui.cancelPendingPrivateSend();
    showError(message || "ارسال پیام خصوصی با خطا مواجه شد.");
}