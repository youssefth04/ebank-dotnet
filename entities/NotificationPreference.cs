namespace ebank.entities
{
    public class NotificationPreference
    {
        public string Id { get; set; }
        public string UserId { get; set; }
        public bool EnableEmailNotifications { get; set; } = true;
        public bool EnablePushNotifications { get; set; } = true;
        public bool EnableTransactionNotifications { get; set; } = true;
        public bool EnableLowBalanceNotifications { get; set; } = true;
        public bool EnableMessageNotifications { get; set; } = true;
        public bool EnableSystemNotifications { get; set; } = true;
        public bool EnableAlertNotifications { get; set; } = true;
        public int LowBalanceThreshold { get; set; } = 1000; // Seuil pour notifications de solde bas

        // Navigation property
        public virtual Employee User { get; set; }
    }
}
