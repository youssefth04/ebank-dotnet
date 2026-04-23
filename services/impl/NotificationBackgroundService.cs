using ebank.repositories;

namespace ebank.services.impl
{
    public class NotificationBackgroundService : BackgroundService
    {
        private readonly IServiceProvider _services;
        private readonly ILogger<NotificationBackgroundService> _logger;

        public NotificationBackgroundService(
            IServiceProvider services,
            ILogger<NotificationBackgroundService> logger)
        {
            _services = services;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Notification Background Service started.");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using (var scope = _services.CreateScope())
                    {
                        var notificationRepository = scope.ServiceProvider
                            .GetRequiredService<INotificationRepository>();

                        // Vérifier les comptes à faible solde
                        await notificationRepository.CheckLowBalanceAccountsAsync();

                        // Nettoyer les anciennes notifications
                        await notificationRepository.DeleteAllReadNotificationsAsync(null, 30);
                    }

                    // Attendre 1 heure avant la prochaine vérification
                    await Task.Delay(TimeSpan.FromHours(1), stoppingToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error in notification background service");
                    await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken);
                }
            }
        }
    }
}
