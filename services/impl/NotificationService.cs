using ebank.entities;
using ebank.entities.dto;
using ebank.repositories;
using Microsoft.AspNetCore.SignalR;
using ebank.Hubs;
namespace ebank.services.impl
{
    public class NotificationService : INotificationService
    {
        private readonly INotificationRepository _notificationRepository;
        private readonly IHubContext<NotificationHub> _hubContext;

        public NotificationService(
            INotificationRepository notificationRepository,
            IHubContext<NotificationHub> hubContext)
        {
            _notificationRepository = notificationRepository;
            _hubContext = hubContext;
        }

        public async Task<IEnumerable<NotificationDto>> GetUserNotificationsAsync(string userId, bool includeRead = false)
        {
            var notifications = await _notificationRepository.GetUserNotificationsAsync(userId, includeRead);
            return notifications.Select(MapToDto);
        }

        public async Task<NotificationDto> GetNotificationByIdAsync(string id, string userId)
        {
            var notification = await _notificationRepository.GetNotificationByIdAsync(id);

            if (notification == null)
                throw new KeyNotFoundException($"Notification with ID {id} not found");

            if (notification.UserId != userId)
                throw new UnauthorizedAccessException("Access denied");

            return MapToDto(notification);
        }

        public async Task<NotificationDto> CreateNotificationAsync(CreateNotificationRequest request)
        {
            var notification = new Notification
            {
                UserId = request.UserId,
                Type = request.Type,
                Title = request.Title,
                Message = request.Message,
                Link = request.Link,
                RelatedEntityId = request.RelatedEntityId,
                RelatedEntityType = request.RelatedEntityType
            };

            var created = await _notificationRepository.CreateNotificationAsync(notification);

            // Envoyer la notification en temps réel via SignalR
            await _hubContext.Clients.User(request.UserId)
                .SendAsync("ReceiveNotification", MapToDto(created));

            // Envoyer le nouveau compteur
            var unreadCount = await GetUnreadCountAsync(request.UserId);
            await _hubContext.Clients.User(request.UserId)
                .SendAsync("UpdateUnreadCount", unreadCount);

            return MapToDto(created);
        }

        public async Task MarkAsReadAsync(string id, string userId)
        {
            var notification = await _notificationRepository.GetNotificationByIdAsync(id);

            if (notification == null)
                throw new KeyNotFoundException($"Notification with ID {id} not found");

            if (notification.UserId != userId)
                throw new UnauthorizedAccessException("Access denied");

            await _notificationRepository.MarkAsReadAsync(id);

            // Mettre à jour le compteur
            var unreadCount = await GetUnreadCountAsync(userId);
            await _hubContext.Clients.User(userId)
                .SendAsync("UpdateUnreadCount", unreadCount);
        }

        public async Task MarkAllAsReadAsync(string userId)
        {
            await _notificationRepository.MarkAllAsReadAsync(userId);

            // Mettre à jour le compteur
            var unreadCount = await GetUnreadCountAsync(userId);
            await _hubContext.Clients.User(userId)
                .SendAsync("UpdateUnreadCount", unreadCount);
            await _hubContext.Clients.User(userId)
                .SendAsync("AllNotificationsRead");
        }

        public async Task DeleteNotificationAsync(string id, string userId)
        {
            var notification = await _notificationRepository.GetNotificationByIdAsync(id);

            if (notification == null)
                throw new KeyNotFoundException($"Notification with ID {id} not found");

            if (notification.UserId != userId)
                throw new UnauthorizedAccessException("Access denied");

            await _notificationRepository.DeleteNotificationAsync(id);

            // Mettre à jour le compteur
            var unreadCount = await GetUnreadCountAsync(userId);
            await _hubContext.Clients.User(userId)
                .SendAsync("UpdateUnreadCount", unreadCount);
        }

        public async Task<UnreadCountDto> GetUnreadCountAsync(string userId)
        {
            var total = await _notificationRepository.GetUnreadCountAsync(userId);
            var byType = await _notificationRepository.GetUnreadCountByTypeAsync(userId);

            return new UnreadCountDto
            {
                Total = total,
                ByType = byType
            };
        }

        // Préférences
        public async Task<NotificationPreferenceDto> GetUserPreferencesAsync(string userId)
        {
            var preferences = await _notificationRepository.GetUserPreferencesAsync(userId);
            return MapToPreferenceDto(preferences);
        }

        public async Task<NotificationPreferenceDto> UpdatePreferencesAsync(string userId, UpdateNotificationPreferenceRequest request)
        {
            var preferences = await _notificationRepository.GetUserPreferencesAsync(userId);

            if (request.EnableEmailNotifications.HasValue)
                preferences.EnableEmailNotifications = request.EnableEmailNotifications.Value;

            if (request.EnablePushNotifications.HasValue)
                preferences.EnablePushNotifications = request.EnablePushNotifications.Value;

            if (request.EnableTransactionNotifications.HasValue)
                preferences.EnableTransactionNotifications = request.EnableTransactionNotifications.Value;

            if (request.EnableLowBalanceNotifications.HasValue)
                preferences.EnableLowBalanceNotifications = request.EnableLowBalanceNotifications.Value;

            if (request.EnableMessageNotifications.HasValue)
                preferences.EnableMessageNotifications = request.EnableMessageNotifications.Value;

            if (request.EnableSystemNotifications.HasValue)
                preferences.EnableSystemNotifications = request.EnableSystemNotifications.Value;

            if (request.EnableAlertNotifications.HasValue)
                preferences.EnableAlertNotifications = request.EnableAlertNotifications.Value;

            if (request.LowBalanceThreshold.HasValue)
                preferences.LowBalanceThreshold = request.LowBalanceThreshold.Value;

            var updated = await _notificationRepository.UpdatePreferencesAsync(preferences);
            return MapToPreferenceDto(updated);
        }

        // Notifications système
        public async Task NotifyTransactionAsync(string userId, string accountNumber, decimal amount, string transactionType)
        {
            var notification = new CreateNotificationRequest
            {
                UserId = userId,
                Type = NotificationType.TRANSACTION,
                Title = $"{transactionType} - {accountNumber}",
                Message = $"{transactionType} of {amount:C} on account {accountNumber}",
                Link = $"/accounts/{accountNumber}"
            };

            await CreateNotificationAsync(notification);
        }

        public async Task NotifyMessageAsync(string userId, string senderName, string conversationId)
        {
            var notification = new CreateNotificationRequest
            {
                UserId = userId,
                Type = NotificationType.MESSAGE,
                Title = "New Message",
                Message = $"You have a new message from {senderName}",
                Link = $"/chat/{conversationId}"
            };

            await CreateNotificationAsync(notification);
        }

        public async Task NotifySystemAlertAsync(string userId, string title, string message)
        {
            var notification = new CreateNotificationRequest
            {
                UserId = userId,
                Type = NotificationType.ALERT,
                Title = title,
                Message = message
            };

            await CreateNotificationAsync(notification);
        }

        // Mappers
        private NotificationDto MapToDto(Notification notification)
        {
            return new NotificationDto
            {
                Id = notification.Id,
                Type = notification.Type.ToString(),
                Title = notification.Title,
                Message = notification.Message,
                IsRead = notification.IsRead,
                CreatedAt = notification.CreatedAt,
                Link = notification.Link
            };
        }

        private NotificationPreferenceDto MapToPreferenceDto(NotificationPreference preference)
        {
            return new NotificationPreferenceDto
            {
                EnableEmailNotifications = preference.EnableEmailNotifications,
                EnablePushNotifications = preference.EnablePushNotifications,
                EnableTransactionNotifications = preference.EnableTransactionNotifications,
                EnableLowBalanceNotifications = preference.EnableLowBalanceNotifications,
                EnableMessageNotifications = preference.EnableMessageNotifications,
                EnableSystemNotifications = preference.EnableSystemNotifications,
                EnableAlertNotifications = preference.EnableAlertNotifications,
                LowBalanceThreshold = preference.LowBalanceThreshold
            };
        }
    }
}
