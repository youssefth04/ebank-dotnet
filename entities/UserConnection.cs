namespace ebank.entities
{
    public class UserConnection
    {
        public string Id { get; set; }
        public string UserId { get; set; }
        public string ConnectionId { get; set; }
        public string UserName { get; set; }
        public DateTime ConnectedAt { get; set; }
        public DateTime? DisconnectedAt { get; set; }
        public bool IsActive => DisconnectedAt == null;
    }
}
