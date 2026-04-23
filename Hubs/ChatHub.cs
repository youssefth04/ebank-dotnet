using ebank.entities;
using ebank.entities.dto;
using ebank.repositories;
using ebank.services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Text.RegularExpressions;

namespace ebank.Hubs
{

    [Authorize]
    public class ChatHub : Hub
    {
        private readonly IChatRepository _chatRepository;
        private readonly IChatService _chatService;
        private static readonly Dictionary<string, string> _userConnections = new();

        public ChatHub(IChatRepository chatRepository, IChatService chatService)
        {
            _chatRepository = chatRepository;
            _chatService = chatService;
        }

        public override async Task OnConnectedAsync()
        {
            var userId = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var userName = Context.User?.FindFirst(ClaimTypes.Name)?.Value;

            if (!string.IsNullOrEmpty(userId))
            {
                var connection = new UserConnection
                {
                    UserId = userId,
                    ConnectionId = Context.ConnectionId,
                    UserName = userName ?? "User"
                };

                await _chatRepository.AddUserConnectionAsync(connection);
                await Clients.Others.SendAsync("UserOnline", userId, userName);
            }

            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception exception)
        {
            var userId = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!string.IsNullOrEmpty(userId))
            {
                await _chatRepository.RemoveUserConnectionAsync(Context.ConnectionId);

                var activeConnections = await _chatRepository.GetUserConnectionsAsync(userId);
                if (!activeConnections.Any())
                {
                    await Clients.Others.SendAsync("UserOffline", userId);
                }
            }

            await base.OnDisconnectedAsync(exception);
        }

        public async Task JoinConversation(string conversationId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, conversationId);
        }

        public async Task LeaveConversation(string conversationId)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, conversationId);
        }

        public async Task SendMessage(SendMessageRequest request)
        {
            var userId = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var userName = Context.User?.FindFirst(ClaimTypes.Name)?.Value;

            if (string.IsNullOrEmpty(userId)) return;

            var message = await _chatService.SendMessageAsync(userId, userName ?? "User", request);

            await Clients.Group(request.ConversationId).SendAsync("ReceiveMessage", message);

            var notification = new MessageNotificationDto
            {
                ConversationId = request.ConversationId,
                Message = message,
                UnreadCount = 1
            };
            await Clients.Group(request.ConversationId).SendAsync("NewMessageNotification", notification);
        }

        public async Task Typing(TypingIndicatorDto indicator)
        {
            var userId = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var userName = Context.User?.FindFirst(ClaimTypes.Name)?.Value;

            if (string.IsNullOrEmpty(userId)) return;

            indicator.UserId = userId;
            indicator.UserName = userName;

            await Clients.Group(indicator.ConversationId).SendAsync("UserTyping", indicator);
        }

        public async Task MarkAsRead(string conversationId)
        {
            var userId = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId)) return;

            await _chatService.MarkConversationAsReadAsync(conversationId, userId);
            await Clients.Group(conversationId).SendAsync("MessagesRead", conversationId, userId);
        }

        public async Task DeleteMessage(string messageId)
        {
            var userId = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId)) return;

            await _chatService.DeleteMessageAsync(messageId, userId);
            await Clients.All.SendAsync("MessageDeleted", messageId);
        }
    }
}
