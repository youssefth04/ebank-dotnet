using ebank.entities;
using ebank.infrastructure;
using Microsoft.EntityFrameworkCore;

namespace ebank.repositories
{
    public class NotificationRepository : INotificationRepository
    {
        private readonly ApplicationDbContext _context;

        public NotificationRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        // Notifications
        public async Task<IEnumerable<Notification>> GetUserNotificationsAsync(string userId, bool includeRead = false)
        {
            var query = _context.Notifications
                .Where(n => n.UserId == userId)
                .OrderByDescending(n => n.CreatedAt);

            if (!includeRead)
            {
                query = (IOrderedQueryable<Notification>)query.Where(n => !n.IsRead);
            }

            return await query.Take(100).ToListAsync(); // Limiter à 100 notifications
        }

        public async Task<Notification> GetNotificationByIdAsync(string id)
        {
            return await _context.Notifications
                .FirstOrDefaultAsync(n => n.Id == id);
        }

        public async Task<Notification> CreateNotificationAsync(Notification notification)
        {
            notification.Id = Guid.NewGuid().ToString();
            notification.CreatedAt = DateTime.UtcNow;
            notification.IsRead = false;

            _context.Notifications.Add(notification);
            await _context.SaveChangesAsync();

            return notification;
        }

        public async Task CreateNotificationsAsync(IEnumerable<Notification> notifications)
        {
            foreach (var notification in notifications)
            {
                notification.Id = Guid.NewGuid().ToString();
                notification.CreatedAt = DateTime.UtcNow;
                notification.IsRead = false;
            }

            _context.Notifications.AddRange(notifications);
            await _context.SaveChangesAsync();
        }

        public async Task<Notification> UpdateNotificationAsync(Notification notification)
        {
            _context.Notifications.Update(notification);
            await _context.SaveChangesAsync();
            return notification;
        }

        public async Task MarkAsReadAsync(string id)
        {
            var notification = await GetNotificationByIdAsync(id);
            if (notification != null)
            {
                notification.IsRead = true;
                notification.ReadAt = DateTime.UtcNow;
                await UpdateNotificationAsync(notification);
            }
        }

        public async Task MarkAllAsReadAsync(string userId)
        {
            var notifications = await _context.Notifications
                .Where(n => n.UserId == userId && !n.IsRead)
                .ToListAsync();

            foreach (var notification in notifications)
            {
                notification.IsRead = true;
                notification.ReadAt = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();
        }

        public async Task DeleteNotificationAsync(string id)
        {
            var notification = await GetNotificationByIdAsync(id);
            if (notification != null)
            {
                _context.Notifications.Remove(notification);
                await _context.SaveChangesAsync();
            }
        }

        public async Task DeleteAllReadNotificationsAsync(string userId, int olderThanDays = 30)
        {
            var cutoffDate = DateTime.UtcNow.AddDays(-olderThanDays);
            var notifications = await _context.Notifications
                .Where(n => n.UserId == userId && n.IsRead && n.CreatedAt < cutoffDate)
                .ToListAsync();

            _context.Notifications.RemoveRange(notifications);
            await _context.SaveChangesAsync();
        }

        // Compteurs
        public async Task<int> GetUnreadCountAsync(string userId)
        {
            return await _context.Notifications
                .CountAsync(n => n.UserId == userId && !n.IsRead);
        }

        public async Task<Dictionary<string, int>> GetUnreadCountByTypeAsync(string userId)
        {
            return await _context.Notifications
                .Where(n => n.UserId == userId && !n.IsRead)
                .GroupBy(n => n.Type)
                .Select(g => new { Type = g.Key.ToString(), Count = g.Count() })
                .ToDictionaryAsync(x => x.Type, x => x.Count);
        }

        // Préférences
        public async Task<NotificationPreference> GetUserPreferencesAsync(string userId)
        {
            var preferences = await _context.NotificationPreferences
                .FirstOrDefaultAsync(p => p.UserId == userId);

            if (preferences == null)
            {
                preferences = new NotificationPreference
                {
                    UserId = userId
                };
                await CreatePreferencesAsync(preferences);
            }

            return preferences;
        }

        public async Task<NotificationPreference> CreatePreferencesAsync(NotificationPreference preferences)
        {
            preferences.Id = Guid.NewGuid().ToString();
            _context.NotificationPreferences.Add(preferences);
            await _context.SaveChangesAsync();
            return preferences;
        }

        public async Task<NotificationPreference> UpdatePreferencesAsync(NotificationPreference preferences)
        {
            _context.NotificationPreferences.Update(preferences);
            await _context.SaveChangesAsync();
            return preferences;
        }

        // Notifications automatiques
        public async Task CheckLowBalanceAccountsAsync()
        {
            var accounts = await _context.Accounts
                .Include(a => a.Customer)
                .Where(a => a.Status == AccountStatus.ACTIVE)
                .ToListAsync();

            foreach (var account in accounts)
            {
                var preferences = await GetUserPreferencesAsync(account.CustomerId);

                if (preferences.EnableLowBalanceNotifications &&
                    account.Balance < preferences.LowBalanceThreshold)
                {
                    // Vérifier si une notification a déjà été envoyée récemment
                    var recentNotification = await _context.Notifications
                        .Where(n => n.UserId == account.CustomerId &&
                               n.Type == NotificationType.LOW_BALANCE &&
                               n.RelatedEntityId == account.Id &&
                               n.CreatedAt > DateTime.UtcNow.AddHours(24))
                        .FirstOrDefaultAsync();

                    if (recentNotification == null)
                    {
                        var notification = new Notification
                        {
                            UserId = account.CustomerId,
                            Type = NotificationType.LOW_BALANCE,
                            Title = "Low Balance Alert",
                            Message = $"Your account {account.AccountNumber} has a low balance of {account.Balance:C}",
                            Link = $"/accounts/{account.Id}",
                            RelatedEntityId = account.Id,
                            RelatedEntityType = "Account"
                        };

                        await CreateNotificationAsync(notification);
                    }
                }
            }
        }

        public async Task GenerateTransactionNotificationAsync(string accountId, decimal amount, string transactionType)
        {
            var account = await _context.Accounts
                .Include(a => a.Customer)
                .FirstOrDefaultAsync(a => a.Id == accountId);

            if (account == null) return;

            var preferences = await GetUserPreferencesAsync(account.CustomerId);

            if (preferences.EnableTransactionNotifications)
            {
                var notification = new Notification
                {
                    UserId = account.CustomerId,
                    Type = NotificationType.TRANSACTION,
                    Title = $"{transactionType} Notification",
                    Message = $"{transactionType} of {amount:C} on account {account.AccountNumber}. New balance: {account.Balance:C}",
                    Link = $"/accounts/{accountId}",
                    RelatedEntityId = accountId,
                    RelatedEntityType = "Transaction"
                };

                await CreateNotificationAsync(notification);
            }
        }
    }
}
