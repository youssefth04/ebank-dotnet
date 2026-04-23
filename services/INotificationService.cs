using ebank.entities.dto;

namespace ebank.services
{
    public interface INotificationService
    {
        Task<IEnumerable<NotificationDto>> GetUserNotificationsAsync(string userId, bool includeRead = false);
        Task<NotificationDto> GetNotificationByIdAsync(string id, string userId);
        Task<NotificationDto> CreateNotificationAsync(CreateNotificationRequest request);
        Task MarkAsReadAsync(string id, string userId);
        Task MarkAllAsReadAsync(string userId);
        Task DeleteNotificationAsync(string id, string userId);
        Task<UnreadCountDto> GetUnreadCountAsync(string userId);

        // Préférences
        Task<NotificationPreferenceDto> GetUserPreferencesAsync(string userId);
        Task<NotificationPreferenceDto> UpdatePreferencesAsync(string userId, UpdateNotificationPreferenceRequest request);

        // Notifications système
        Task NotifyTransactionAsync(string userId, string accountNumber, decimal amount, string transactionType);
        Task NotifyMessageAsync(string userId, string senderName, string conversationId);
        Task NotifySystemAlertAsync(string userId, string title, string message);
    }
}
