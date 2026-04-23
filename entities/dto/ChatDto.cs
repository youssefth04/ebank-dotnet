namespace ebank.entities.dto
{
    public class ConversationDto
    {
        public string Id { get; set; }
        public string ParticipantId { get; set; }
        public string ParticipantName { get; set; }
        public string? ParticipantAvatar { get; set; }
        public string LastMessage { get; set; }
        public DateTime LastMessageAt { get; set; }
        public int UnreadCount { get; set; }
        public bool IsOnline { get; set; }
    }

    public class ChatMessageDto
    {
        public string Id { get; set; }
        public string ConversationId { get; set; }
        public string SenderId { get; set; }
        public string SenderName { get; set; }
        public string Content { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsOwn { get; set; }
        public bool IsRead { get; set; }
    }

    public class SendMessageRequest
    {
        public string ConversationId { get; set; }
        public string Content { get; set; }
    }

    public class CreateConversationRequest
    {
        public string ParticipantId { get; set; }
        public string ParticipantName { get; set; }
        public string? InitialMessage { get; set; }
    }

    public class MarkAsReadRequest
    {
        public string ConversationId { get; set; }
    }

    public class TypingIndicatorDto
    {
        public string ConversationId { get; set; }
        public string UserId { get; set; }
        public string UserName { get; set; }
        public bool IsTyping { get; set; }
    }

    public class MessageNotificationDto
    {
        public string ConversationId { get; set; }
        public ChatMessageDto Message { get; set; }
        public int UnreadCount { get; set; }
    }
}
