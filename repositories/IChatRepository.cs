using ebank.entities;

namespace ebank.repositories
{
    public interface IChatRepository
    {
        // Conversations
        Task<IEnumerable<Conversation>> GetUserConversationsAsync(string userId);
        Task<Conversation> GetConversationByIdAsync(string conversationId);
        Task<Conversation> GetConversationBetweenUsersAsync(string userId1, string userId2);
        Task<Conversation> CreateConversationAsync(Conversation conversation);
        Task<Conversation> UpdateConversationAsync(Conversation conversation);
        Task DeleteConversationAsync(string conversationId);

        // Messages
        Task<IEnumerable<ChatMessage>> GetMessagesAsync(string conversationId, int page = 1, int limit = 50);
        Task<ChatMessage> GetMessageByIdAsync(string messageId);
        Task<ChatMessage> CreateMessageAsync(ChatMessage message);
        Task<ChatMessage> UpdateMessageAsync(ChatMessage message);
        Task DeleteMessageAsync(string messageId);
        Task MarkMessagesAsReadAsync(string conversationId, string userId);
        Task<int> GetUnreadCountAsync(string conversationId, string userId);

        // User connections (pour SignalR)
        Task AddUserConnectionAsync(UserConnection connection);
        Task RemoveUserConnectionAsync(string connectionId);
        Task<IEnumerable<UserConnection>> GetUserConnectionsAsync(string userId);
        Task<bool> IsUserOnlineAsync(string userId);
        Task UpdateUserConnectionAsync(string connectionId);
    }
}
