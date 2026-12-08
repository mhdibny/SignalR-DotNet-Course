#region Usings

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.SignalR;
using SignalRChatRoom.Services;

#endregion

namespace SignalRChatRoom.Hubs
{
    [Authorize]
    public class ChatHub : Hub
    {
        #region Constants & Fields

        private const string CurrentRoomKey = "CurrentRoom";
        private static readonly HashSet<string> AllowedRooms =
            new(StringComparer.OrdinalIgnoreCase)
            {
                "general", "signalr", "dotnet"
            };

        #endregion

        #region Private Helpers

        private string? GetCurrentRoom()
        {
            return Context.Items
                .TryGetValue(CurrentRoomKey, out var room)
                ? room as string
                : null;
        }

        private string? GetCurrentUsername()
        {
            return Context.User.Identity.Name;
        }

        private async Task UpdateRoomUsers(string roomName)
        {
            var users = _presenceStore.GetMembers(roomName);
            await Clients.Group(roomName).SendAsync("UpdateRoomUsers", users);
        }

        #endregion

        #region Constructor & Dependencies

        private readonly RoomPresenceStore _presenceStore;
        private readonly UserManager<IdentityUser> _userManager;

        public ChatHub(RoomPresenceStore presenceStore, UserManager<IdentityUser> userManager)
        {
            _presenceStore = presenceStore;
            _userManager = userManager;
        }

        #endregion

        public async Task<bool> JoinRoom(string roomName)
        {
            string username = GetCurrentUsername()!;

            if (AllowedRooms.Contains(roomName) is false)
            {
                return false;
            }

            var currentRoom = GetCurrentRoom();
            if (currentRoom == roomName)
            {
                return true;
            }

            if (currentRoom is not null)
            {
                await Groups.RemoveFromGroupAsync(Context.ConnectionId, currentRoom);

                await Clients.OthersInGroup(currentRoom)
                    .SendAsync("UserLeft", currentRoom, username);

                _presenceStore.RemoveMember(Context.ConnectionId);


                await UpdateRoomUsers(currentRoom);
            }


            await Groups.AddToGroupAsync(Context.ConnectionId, roomName);
            Context.Items[CurrentRoomKey] = roomName;

            _presenceStore.AddMember(Context.ConnectionId, roomName, username, Context.UserIdentifier);

            await Clients.OthersInGroup(roomName)
                .SendAsync("UserJoined", roomName, username);



            await UpdateRoomUsers(roomName);

            return true;

        }

        public async Task<bool> LeaveRoom()
        {
            var currentRoom = GetCurrentRoom();
            var username = GetCurrentUsername() ?? "یک کاربر";
            if (currentRoom is null)
            {
                return false;
            }

            await Groups.RemoveFromGroupAsync(Context.ConnectionId, currentRoom);

            await Clients.OthersInGroup(currentRoom)
                .SendAsync("UserLeft", currentRoom, username);

            Context.Items.Remove(CurrentRoomKey);

            _presenceStore.RemoveMember(Context.ConnectionId);
            await UpdateRoomUsers(currentRoom);
            return true;
        }

        public async Task<bool> SendMessage(string message)
        {
            string username = GetCurrentUsername()!;

            var currentRoom = GetCurrentRoom();
            if (currentRoom is null)
            {
                return false;
            }

            await Clients.Groups(currentRoom).SendAsync(
                    "ReceiveMessage",
                    currentRoom,
                    username,
                    message,
                    DateTimeOffset.UtcNow
                );

            return true;
        }

        public async Task SendPrivateMessage(string receiverUsername, string message)
        {
            var receiver = await _userManager.FindByNameAsync(receiverUsername);
            if (receiver is null)
            {
                await Clients.Caller.SendAsync("ShowError", "کاربر مورد نظر پیدا نشد!");
                return;
            }

            var senderName = Context.User.Identity.Name;

            await Clients.User(receiver.Id)
                .SendAsync("ReceivePrivateMessage", senderName, message);
        }

        public async override Task OnDisconnectedAsync(Exception? exception)
        {
            var username = GetCurrentUsername();
            var roomName = GetCurrentRoom();
            if (username is not null && roomName is not null)
            {
                await Clients.OthersInGroup(roomName)
                    .SendAsync("UserLeft", roomName, username);

                _presenceStore.RemoveMember(Context.ConnectionId);
                await UpdateRoomUsers(roomName);
            }

            await base.OnDisconnectedAsync(exception);
        }
    }
}
