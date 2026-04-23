namespace ebank.entities.dto
{
    public class NotificationDto
    {
        public string Id { get; set; }
        public string Type { get; set; }
        public string Title { get; set; }
        public string Message { get; set; }
        public bool IsRead { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? Link { get; set; }
    }

    public class CreateNotificationRequest
    {
        public string UserId { get; set; }
        public NotificationType Type { get; set; }
        public string Title { get; set; }
        public string Message { get; set; }
        public string? Link { get; set; }
        public string? RelatedEntityId { get; set; }
        public string? RelatedEntityType { get; set; }
    }

    public class NotificationPreferenceDto
    {
        public bool EnableEmailNotifications { get; set; }
        public bool EnablePushNotifications { get; set; }
        public bool EnableTransactionNotifications { get; set; }
        public bool EnableLowBalanceNotifications { get; set; }
        public bool EnableMessageNotifications { get; set; }
        public bool EnableSystemNotifications { get; set; }
        public bool EnableAlertNotifications { get; set; }
        public int LowBalanceThreshold { get; set; }
    }

    public class UpdateNotificationPreferenceRequest
    {
        public bool? EnableEmailNotifications { get; set; }
        public bool? EnablePushNotifications { get; set; }
        public bool? EnableTransactionNotifications { get; set; }
        public bool? EnableLowBalanceNotifications { get; set; }
        public bool? EnableMessageNotifications { get; set; }
        public bool? EnableSystemNotifications { get; set; }
        public bool? EnableAlertNotifications { get; set; }
        public int? LowBalanceThreshold { get; set; }
    }

    public class MarkAsReadRequestNotification
    {
        public List<string> NotificationIds { get; set; }
    }

    public class UnreadCountDto
    {
        public int Total { get; set; }
        public Dictionary<string, int> ByType { get; set; }
    }
}
