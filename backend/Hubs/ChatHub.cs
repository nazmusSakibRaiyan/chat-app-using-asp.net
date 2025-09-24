using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;

namespace ChatCollaborationApi.Hubs
{
    [Authorize]
    public class ChatHub : Hub
    {
        private readonly ILogger<ChatHub> _logger;

        public ChatHub(ILogger<ChatHub> logger)
        {
            _logger = logger;
        }

        public override async Task OnConnectedAsync()
        {
            var userId = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var username = Context.User?.FindFirst(ClaimTypes.Name)?.Value;
            
            _logger.LogInformation("User {Username} (ID: {UserId}) connected to ChatHub", username, userId);
            
            // Add user to a group (for future room-based chat)
            await Groups.AddToGroupAsync(Context.ConnectionId, "GeneralChat");
            
            // Notify others that a user has joined
            await Clients.Others.SendAsync("UserConnected", username);
            
            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            var userId = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var username = Context.User?.FindFirst(ClaimTypes.Name)?.Value;
            
            _logger.LogInformation("User {Username} (ID: {UserId}) disconnected from ChatHub", username, userId);
            
            // Remove user from groups
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, "GeneralChat");
            
            // Notify others that a user has left
            await Clients.Others.SendAsync("UserDisconnected", username);
            
            await base.OnDisconnectedAsync(exception);
        }

        // Placeholder methods for future chat functionality
        public async Task SendMessage(string message)
        {
            var username = Context.User?.FindFirst(ClaimTypes.Name)?.Value;
            
            _logger.LogInformation("User {Username} sent message: {Message}", username, message);
            
            // For now, just echo the message back to all clients in the general chat
            await Clients.Group("GeneralChat").SendAsync("ReceiveMessage", username, message, DateTime.UtcNow);
        }

        public async Task JoinRoom(string roomName)
        {
            var username = Context.User?.FindFirst(ClaimTypes.Name)?.Value;
            
            await Groups.AddToGroupAsync(Context.ConnectionId, roomName);
            
            _logger.LogInformation("User {Username} joined room {RoomName}", username, roomName);
            
            await Clients.Group(roomName).SendAsync("UserJoinedRoom", username, roomName);
        }

        public async Task LeaveRoom(string roomName)
        {
            var username = Context.User?.FindFirst(ClaimTypes.Name)?.Value;
            
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, roomName);
            
            _logger.LogInformation("User {Username} left room {RoomName}", username, roomName);
            
            await Clients.Group(roomName).SendAsync("UserLeftRoom", username, roomName);
        }

        public async Task SendTypingIndicator(string roomName, bool isTyping)
        {
            var username = Context.User?.FindFirst(ClaimTypes.Name)?.Value;
            
            await Clients.OthersInGroup(roomName).SendAsync("TypingIndicator", username, isTyping);
        }
    }
}