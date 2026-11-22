using FundRise.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace FundRise.Infra.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Role> Roles { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Campaign> Campaigns { get; set; }
        public DbSet<RewardTier> RewardTiers { get; set; }
        public DbSet<Pledge> Pledges { get; set; }
        public DbSet<CampaignUpdate> CampaignUpdates { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<CampaignFollower> CampaignFollowers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Role
            modelBuilder.Entity<Role>(entity =>
            {
                entity.Property(r => r.Name).HasMaxLength(50);
                entity.HasIndex(r => r.Name).IsUnique();
            });

            // User 
            modelBuilder.Entity<User>(entity =>
            {
                entity.Property(u => u.FullName).HasMaxLength(100);
                entity.Property(u => u.Email).HasMaxLength(150);
                entity.Property(u => u.PhoneNumber).HasMaxLength(20);

                entity.HasIndex(u => u.Email).IsUnique();

                entity.HasOne(u => u.Role)
                      .WithMany(r => r.Users)
                      .HasForeignKey(u => u.RoleId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // Category 
            modelBuilder.Entity<Category>(entity =>
            {
                entity.Property(c => c.Name).HasMaxLength(100);
                entity.HasIndex(c => c.Name).IsUnique();
            });

            // Campaign
            modelBuilder.Entity<Campaign>(entity =>
            {
                entity.Property(c => c.Title).HasMaxLength(200);
                entity.Property(c => c.Summary).HasMaxLength(500);

                entity.Property(c => c.Goal).HasPrecision(18, 2);
                entity.Property(c => c.RaisedAmount).HasPrecision(18, 2);

                entity.Property(c => c.Status)
                      .HasConversion<string>()
                      .HasMaxLength(20);

                entity.HasOne(c => c.Owner)
                      .WithMany(u => u.OwnedCampaigns)
                      .HasForeignKey(c => c.OwnerId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(c => c.Category)
                      .WithMany(cat => cat.Campaigns)
                      .HasForeignKey(c => c.CategoryId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // RewardTier
            modelBuilder.Entity<RewardTier>(entity =>
            {
                entity.Property(t => t.Title).HasMaxLength(150);
                entity.Property(t => t.MinAmount).HasPrecision(18, 2);

                entity.HasOne(t => t.Campaign)
                      .WithMany(c => c.RewardTiers)
                      .HasForeignKey(t => t.CampaignId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // Pledge
            modelBuilder.Entity<Pledge>(entity =>
            {
                entity.Property(p => p.Amount).HasPrecision(18, 2);

                entity.Property(p => p.Status)
                      .HasConversion<string>()
                      .HasMaxLength(20);

                entity.HasIndex(p => p.GatewayReference).IsUnique();

                entity.HasOne(p => p.Campaign)
                      .WithMany(c => c.Pledges)
                      .HasForeignKey(p => p.CampaignId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(p => p.Backer)
                      .WithMany(u => u.Pledges)
                      .HasForeignKey(p => p.BackerId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(p => p.RewardTier)
                      .WithMany(t => t.Pledges)
                      .HasForeignKey(p => p.RewardTierId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // CampaignUpdate 
            modelBuilder.Entity<CampaignUpdate>(entity =>
            {
                entity.Property(u => u.Title).HasMaxLength(200);

                entity.HasOne(u => u.Campaign)
                      .WithMany(c => c.Updates)
                      .HasForeignKey(u => u.CampaignId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // Notification
            modelBuilder.Entity<Notification>(entity =>
            {
                entity.Property(n => n.Title).HasMaxLength(200);

                entity.HasOne(n => n.User)
                      .WithMany(u => u.Notifications)
                      .HasForeignKey(n => n.UserId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // CampaignFollower
            modelBuilder.Entity<CampaignFollower>(entity =>
            {
                entity.HasKey(f => new { f.CampaignId, f.UserId });

                entity.HasOne(f => f.Campaign)
                      .WithMany(c => c.Followers)
                      .HasForeignKey(f => f.CampaignId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(f => f.User)
                      .WithMany(u => u.FollowedCampaigns)
                      .HasForeignKey(f => f.UserId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // Seed Data
            modelBuilder.Entity<Role>().HasData(
                new Role { Id = 1, Name = "Admin" },
                new Role { Id = 2, Name = "CampaignOwner" },
                new Role { Id = 3, Name = "Backer" }
            );

            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Community" },
                new Category { Id = 2, Name = "Education" },
                new Category { Id = 3, Name = "Health" },
                new Category { Id = 4, Name = "Environment" },
                new Category { Id = 5, Name = "Technology" }
            );
        }
    }
}