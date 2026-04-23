using ebank.entities;

namespace ebank.repositories
{
    public interface INotificationRepository
    {
        // Notifications
        Task<IEnumerable<Notification>> GetUserNotificationsAsync(string userId, bool includeRead = false);
        Task<Notification> GetNotificationByIdAsync(string id);
        Task<Notification> CreateNotificationAsync(Notification notification);
        Task CreateNotificationsAsync(IEnumerable<Notification> notifications);
        Task<Notification> UpdateNotificationAsync(Notification notification);
        Task MarkAsReadAsync(string id);
        Task MarkAllAsReadAsync(string userId);
        Task DeleteNotificationAsync(string id);
        Task DeleteAllReadNotificationsAsync(string userId, int olderThanDays = 30);

        // Compteurs
        Task<int> GetUnreadCountAsync(string userId);
        Task<Dictionary<string, int>> GetUnreadCountByTypeAsync(string userId);

        // Préférences
        Task<NotificationPreference> GetUserPreferencesAsync(string userId);
        Task<NotificationPreference> CreatePreferencesAsync(NotificationPreference preferences);
        Task<NotificationPreference> UpdatePreferencesAsync(NotificationPreference preferences);

        // Notifications automatiques
        Task CheckLowBalanceAccountsAsync();
        Task GenerateTransactionNotificationAsync(string accountId, decimal amount, string transactionType);
    }
}
