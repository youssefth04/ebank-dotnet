namespace ebank.entities
{
    public class Conversation
    {
        public string Id { get; set; }
        public string ParticipantId { get; set; }
        public string ParticipantName { get; set; }
        public string? ParticipantAvatar { get; set; }
        public string LastMessage { get; set; }
        public DateTime LastMessageAt { get; set; }
        public int UnreadCount { get; set; }
        public bool IsOnline { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; }

        // Navigation property
        public virtual ICollection<ChatMessage> Messages { get; set; }
    }
}
