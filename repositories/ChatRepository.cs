using ebank.entities;
using ebank.infrastructure;
using Microsoft.EntityFrameworkCore;
namespace ebank.repositories
{
    public class ChatRepository : IChatRepository
    {
        private readonly ApplicationDbContext _context;

        public ChatRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        // Conversations
        public async Task<IEnumerable<Conversation>> GetUserConversationsAsync(string userId)
        {
            return await _context.Conversations
                .Where(c => c.CreatedBy == userId || c.ParticipantId == userId)
                .OrderByDescending(c => c.LastMessageAt)
                .ToListAsync();
        }

        public async Task<Conversation> GetConversationByIdAsync(string conversationId)
        {
            return await _context.Conversations
                .Include(c => c.Messages)
                .FirstOrDefaultAsync(c => c.Id == conversationId);
        }

        public async Task<Conversation> GetConversationBetweenUsersAsync(string userId1, string userId2)
        {
            return await _context.Conversations
                .FirstOrDefaultAsync(c =>
                    (c.CreatedBy == userId1 && c.ParticipantId == userId2) ||
                    (c.CreatedBy == userId2 && c.ParticipantId == userId1));
        }

        public async Task<Conversation> CreateConversationAsync(Conversation conversation)
        {
            conversation.Id = Guid.NewGuid().ToString();
            conversation.CreatedAt = DateTime.UtcNow;
            conversation.LastMessageAt = DateTime.UtcNow;

            _context.Conversations.Add(conversation);
            await _context.SaveChangesAsync();

            return conversation;
        }

        public async Task<Conversation> UpdateConversationAsync(Conversation conversation)
        {
            _context.Conversations.Update(conversation);
            await _context.SaveChangesAsync();
            return conversation;
        }

        public async Task DeleteConversationAsync(string conversationId)
        {
            var conversation = await GetConversationByIdAsync(conversationId);
            if (conversation != null)
            {
                _context.Conversations.Remove(conversation);
                await _context.SaveChangesAsync();
            }
        }

        // Messages
        public async Task<IEnumerable<ChatMessage>> GetMessagesAsync(string conversationId, int page = 1, int limit = 50)
        {
            return await _context.Messages
                .Where(m => m.ConversationId == conversationId && !m.IsDeleted)
                .OrderByDescending(m => m.CreatedAt)
                .Skip((page - 1) * limit)
                .Take(limit)
                .ToListAsync();
        }

        public async Task<ChatMessage> GetMessageByIdAsync(string messageId)
        {
            return await _context.Messages
                .FirstOrDefaultAsync(m => m.Id == messageId && !m.IsDeleted);
        }

        public async Task<ChatMessage> CreateMessageAsync(ChatMessage message)
        {
            message.Id = Guid.NewGuid().ToString();
            message.CreatedAt = DateTime.UtcNow;
            message.IsRead = false;

            _context.Messages.Add(message);

            // Mettre à jour la conversation
            var conversation = await GetConversationByIdAsync(message.ConversationId);
            if (conversation != null)
            {
                conversation.LastMessage = message.Content;
                conversation.LastMessageAt = message.CreatedAt;
                conversation.UnreadCount++;
                _context.Conversations.Update(conversation);
            }

            await _context.SaveChangesAsync();
            return message;
        }

        public async Task<ChatMessage> UpdateMessageAsync(ChatMessage message)
        {
            _context.Messages.Update(message);
            await _context.SaveChangesAsync();
            return message;
        }

        public async Task DeleteMessageAsync(string messageId)
        {
            var message = await GetMessageByIdAsync(messageId);
            if (message != null)
            {
                message.IsDeleted = true;
                await UpdateMessageAsync(message);
            }
        }

        public async Task MarkMessagesAsReadAsync(string conversationId, string userId)
        {
            var messages = await _context.Messages
                .Where(m => m.ConversationId == conversationId &&
                       m.SenderId != userId &&
                       !m.IsRead)
                .ToListAsync();

            foreach (var message in messages)
            {
                message.IsRead = true;
                message.ReadAt = DateTime.UtcNow;
            }

            var conversation = await GetConversationByIdAsync(conversationId);
            if (conversation != null)
            {
                conversation.UnreadCount = 0;
                _context.Conversations.Update(conversation);
            }

            await _context.SaveChangesAsync();
        }

        public async Task<int> GetUnreadCountAsync(string conversationId, string userId)
        {
            return await _context.Messages
                .CountAsync(m => m.ConversationId == conversationId &&
                            m.SenderId != userId &&
                            !m.IsRead);
        }

        // User connections (pour SignalR)
        public async Task AddUserConnectionAsync(UserConnection connection)
        {
            connection.Id = Guid.NewGuid().ToString();
            connection.ConnectedAt = DateTime.UtcNow;

            _context.UserConnections.Add(connection);
            await _context.SaveChangesAsync();
        }

        public async Task RemoveUserConnectionAsync(string connectionId)
        {
            var connection = await _context.UserConnections
                .FirstOrDefaultAsync(c => c.ConnectionId == connectionId);

            if (connection != null)
            {
                connection.DisconnectedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<UserConnection>> GetUserConnectionsAsync(string userId)
        {
            return await _context.UserConnections
                .Where(c => c.UserId == userId && c.IsActive)
                .ToListAsync();
        }

        public async Task<bool> IsUserOnlineAsync(string userId)
        {
            return await _context.UserConnections
                .AnyAsync(c => c.UserId == userId && c.IsActive);
        }

        public async Task UpdateUserConnectionAsync(string connectionId)
        {
            var connection = await _context.UserConnections
                .FirstOrDefaultAsync(c => c.ConnectionId == connectionId);

            if (connection != null)
            {
                connection.ConnectedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();
            }
        }
    }
}
