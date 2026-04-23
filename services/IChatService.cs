using ebank.entities.dto;

namespace ebank.services
{
    public interface IChatService
    {
        // Conversations
        Task<IEnumerable<ConversationDto>> GetUserConversationsAsync(string userId);
        Task<ConversationDto> GetOrCreateConversationAsync(string currentUserId, CreateConversationRequest request);

        // Messages
        Task<IEnumerable<ChatMessageDto>> GetMessagesAsync(string conversationId, string userId, int page = 1, int limit = 50);
        Task<ChatMessageDto> SendMessageAsync(string userId, string userName, SendMessageRequest request);
        Task DeleteMessageAsync(string messageId, string userId);
        Task MarkConversationAsReadAsync(string conversationId, string userId);

        // Real-time
        Task NotifyTypingAsync(string userId, string userName, TypingIndicatorDto indicator);
        Task NotifyMessageDeliveredAsync(string conversationId, string messageId);
    }
}
