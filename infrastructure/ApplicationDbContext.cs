using ebank.entities;
using Microsoft.EntityFrameworkCore;

namespace ebank.infrastructure
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<AuthUser> Users { get; set; }
        public DbSet<BankAccount> Accounts { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Conversation> Conversations { get; set; }
        public DbSet<ChatMessage> Messages { get; set; }
        public DbSet<UserConnection> UserConnections { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<NotificationPreference> NotificationPreferences { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Customer>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.Email).IsUnique();
                entity.HasIndex(e => e.Phone);

                entity.Property(e => e.Id).HasColumnType("varchar(36)").HasMaxLength(36);
                entity.Property(e => e.FirstName).IsRequired().HasColumnType("varchar(50)").HasMaxLength(50);
                entity.Property(e => e.LastName).IsRequired().HasColumnType("varchar(50)").HasMaxLength(50);
                entity.Property(e => e.Email).IsRequired().HasColumnType("varchar(100)").HasMaxLength(100);
                entity.Property(e => e.Phone).IsRequired().HasColumnType("varchar(20)").HasMaxLength(20);
                entity.Property(e => e.Address).IsRequired().HasColumnType("varchar(200)").HasMaxLength(200);
                entity.Property(e => e.CreatedAt).HasColumnType("datetime");

                entity.HasMany(e => e.Accounts)
                    .WithOne(e => e.Customer)
                    .HasForeignKey(e => e.CustomerId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<AuthUser>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.Email).IsUnique();

                entity.Property(e => e.Id).HasColumnType("varchar(36)").HasMaxLength(36);
                entity.Property(e => e.Name).IsRequired().HasColumnType("varchar(100)").HasMaxLength(100);
                entity.Property(e => e.Email).IsRequired().HasColumnType("varchar(100)").HasMaxLength(100);
                entity.Property(e => e.Role).IsRequired().HasColumnType("varchar(50)").HasMaxLength(50);
                entity.Property(e => e.PasswordHash).IsRequired().HasColumnType("varchar(255)").HasMaxLength(255);
                entity.Property(e => e.Avatar).HasColumnType("varchar(500)").HasMaxLength(500);
            });

            modelBuilder.Entity<BankAccount>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.AccountNumber).IsUnique();

                entity.Property(e => e.Id).HasColumnType("varchar(36)").HasMaxLength(36);
                entity.Property(e => e.AccountNumber).IsRequired().HasColumnType("varchar(20)").HasMaxLength(20);
                entity.Property(e => e.Balance).HasColumnType("decimal(18,2)");
                entity.Property(e => e.Type).HasConversion<int>();
                entity.Property(e => e.Status).HasConversion<int>();
                entity.Property(e => e.CustomerId).IsRequired().HasColumnType("varchar(36)").HasMaxLength(36);
                entity.Property(e => e.CustomerName).IsRequired().HasColumnType("varchar(100)").HasMaxLength(100);
                entity.Property(e => e.CreatedAt).HasColumnType("datetime");

                entity.HasOne(e => e.Customer)
                    .WithMany(e => e.Accounts)
                    .HasForeignKey(e => e.CustomerId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Transaction>(entity =>
            {
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id).HasColumnType("varchar(36)").HasMaxLength(36);
                entity.Property(e => e.AccountId).IsRequired().HasColumnType("varchar(36)").HasMaxLength(36);
                entity.Property(e => e.TransactionType).IsRequired().HasColumnType("varchar(20)").HasMaxLength(20);
                entity.Property(e => e.Amount).HasColumnType("decimal(18,2)");
                entity.Property(e => e.BalanceAfter).HasColumnType("decimal(18,2)");
                entity.Property(e => e.Description).HasColumnType("varchar(500)").HasMaxLength(500);
                entity.Property(e => e.CreatedAt).HasColumnType("datetime");
                entity.Property(e => e.RelatedAccountNumber).HasColumnType("varchar(20)").HasMaxLength(20);
                entity.Property(e => e.Status).HasConversion<int>().HasDefaultValue(TransactionStatus.SUCCESS);

                entity.HasOne(d => d.Account)
                    .WithMany(p => p.Transactions)
                    .HasForeignKey(d => d.AccountId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Employee>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.Email).IsUnique();
                entity.HasIndex(e => e.Role);

                entity.Property(e => e.Id).HasColumnType("varchar(36)").HasMaxLength(36);
                entity.Property(e => e.Name).IsRequired().HasColumnType("varchar(100)").HasMaxLength(100);
                entity.Property(e => e.Email).IsRequired().HasColumnType("varchar(100)").HasMaxLength(100);
                entity.Property(e => e.PasswordHash).IsRequired().HasColumnType("varchar(255)").HasMaxLength(255);
                entity.Property(e => e.Role).HasConversion<int>();
                entity.Property(e => e.Status).HasConversion<int>();
                entity.Property(e => e.Department).HasColumnType("varchar(50)").HasMaxLength(50);
                entity.Property(e => e.Phone).HasColumnType("varchar(20)").HasMaxLength(20);
                entity.Property(e => e.CreatedAt).HasColumnType("datetime");
                entity.Property(e => e.LastLoginAt).HasColumnType("datetime");
            });

            modelBuilder.Entity<Conversation>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnType("varchar(36)").HasMaxLength(36);
                entity.Property(e => e.ParticipantId).IsRequired().HasColumnType("varchar(36)").HasMaxLength(36);
                entity.Property(e => e.ParticipantName).IsRequired().HasColumnType("varchar(100)").HasMaxLength(100);
                entity.Property(e => e.ParticipantAvatar).HasColumnType("varchar(500)").HasMaxLength(500);
                entity.Property(e => e.LastMessage).IsRequired().HasColumnType("varchar(500)").HasMaxLength(500);
                entity.Property(e => e.LastMessageAt).HasColumnType("datetime");
                entity.Property(e => e.CreatedBy).IsRequired().HasColumnType("varchar(36)").HasMaxLength(36);
                entity.Property(e => e.CreatedAt).HasColumnType("datetime");

                entity.HasMany(e => e.Messages)
                    .WithOne(m => m.Conversation)
                    .HasForeignKey(m => m.ConversationId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<ChatMessage>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnType("varchar(36)").HasMaxLength(36);
                entity.Property(e => e.ConversationId).IsRequired().HasColumnType("varchar(36)").HasMaxLength(36);
                entity.Property(e => e.SenderId).IsRequired().HasColumnType("varchar(36)").HasMaxLength(36);
                entity.Property(e => e.SenderName).IsRequired().HasColumnType("varchar(100)").HasMaxLength(100);
                entity.Property(e => e.Content).IsRequired().HasColumnType("varchar(1000)").HasMaxLength(1000);
                entity.Property(e => e.CreatedAt).HasColumnType("datetime");
                entity.Property(e => e.ReadAt).HasColumnType("datetime");

                entity.HasIndex(e => e.ConversationId);
                entity.HasIndex(e => e.CreatedAt);
            });

            modelBuilder.Entity<UserConnection>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnType("varchar(36)").HasMaxLength(36);
                entity.Property(e => e.UserId).IsRequired().HasColumnType("varchar(36)").HasMaxLength(36);
                entity.Property(e => e.ConnectionId).IsRequired().HasColumnType("varchar(100)").HasMaxLength(100);
                entity.Property(e => e.UserName).IsRequired().HasColumnType("varchar(100)").HasMaxLength(100);
                entity.Property(e => e.ConnectedAt).HasColumnType("datetime");
                entity.Property(e => e.DisconnectedAt).HasColumnType("datetime");

                entity.HasIndex(e => e.ConnectionId).IsUnique();
                entity.HasIndex(e => e.UserId);
            });

            modelBuilder.Entity<Notification>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnType("varchar(36)").HasMaxLength(36);
                entity.Property(e => e.UserId).IsRequired().HasColumnType("varchar(36)").HasMaxLength(36);
                entity.Property(e => e.Type).HasConversion<int>();
                entity.Property(e => e.Title).IsRequired().HasColumnType("varchar(200)").HasMaxLength(200);
                entity.Property(e => e.Message).IsRequired().HasColumnType("varchar(1000)").HasMaxLength(1000);
                entity.Property(e => e.CreatedAt).HasColumnType("datetime");
                entity.Property(e => e.ReadAt).HasColumnType("datetime");
                entity.Property(e => e.Link).HasColumnType("varchar(500)").HasMaxLength(500);
                entity.Property(e => e.RelatedEntityId).HasColumnType("varchar(36)").HasMaxLength(36);
                entity.Property(e => e.RelatedEntityType).HasColumnType("varchar(50)").HasMaxLength(50);

                entity.HasIndex(e => new { e.UserId, e.IsRead });
                entity.HasIndex(e => e.CreatedAt);
            });

            modelBuilder.Entity<NotificationPreference>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnType("varchar(36)").HasMaxLength(36);
                entity.Property(e => e.UserId).IsRequired().HasColumnType("varchar(36)").HasMaxLength(36);
                entity.Property(e => e.EnableEmailNotifications).HasDefaultValue(true);
                entity.Property(e => e.EnablePushNotifications).HasDefaultValue(true);
                entity.Property(e => e.EnableTransactionNotifications).HasDefaultValue(true);
                entity.Property(e => e.EnableLowBalanceNotifications).HasDefaultValue(true);
                entity.Property(e => e.EnableMessageNotifications).HasDefaultValue(true);
                entity.Property(e => e.EnableSystemNotifications).HasDefaultValue(true);
                entity.Property(e => e.EnableAlertNotifications).HasDefaultValue(true);
                entity.Property(e => e.LowBalanceThreshold).HasDefaultValue(1000);

                entity.HasIndex(e => e.UserId).IsUnique();
            });
        }
    }
}
