namespace ebank.entities
{
    public class Notification
    {
        public string Id { get; set; }
        public string UserId { get; set; }
        public NotificationType Type { get; set; }
        public string Title { get; set; }
        public string Message { get; set; }
        public bool IsRead { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? ReadAt { get; set; }
        public string? Link { get; set; }
        public string? RelatedEntityId { get; set; } // ID de l'entité liée (transaction, message, etc.)
        public string? RelatedEntityType { get; set; } // Type d'entité liée

        // Navigation property
        public virtual Employee User { get; set; }
    }

}
