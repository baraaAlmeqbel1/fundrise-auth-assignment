using FundRise.Core.Entities;
using FundRise.Core.Enums;
using FundRise.Infra.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FundRise.Infra
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(AppDbContext context)
        {
            if (await context.Roles.AnyAsync() || await context.Users.AnyAsync())
                return;
            var roles = new List<Role>
            {
                new Role { Name = "Admin" },
                new Role { Name = "CampaignOwner" },
                new Role { Name = "Backer" }
            };
            await context.Roles.AddRangeAsync(roles);
            await context.SaveChangesAsync();

            var adminRoleId = roles.First(r => r.Name == "Admin").Id;
            var ownerRoleId = roles.First(r => r.Name == "CampaignOwner").Id;
            var backerRoleId = roles.First(r => r.Name == "Backer").Id;

            var passwordHasher = new Microsoft.AspNetCore.Identity.PasswordHasher<User>();
            var seedUser = new User();
            string defaultPasswordHash = passwordHasher.HashPassword(seedUser, "Password123!");
            var admin = new User { FullName = "System Admin", Email = "admin@fundrise.com", PhoneNumber = "0790000000", PasswordHash = defaultPasswordHash, RoleId = adminRoleId };
            var owner1 = new User { FullName = "Ahmad Owner", Email = "ahmad@test.com", PhoneNumber = "0791111111", PasswordHash = defaultPasswordHash, RoleId = ownerRoleId, OwnerSince = DateTime.UtcNow.AddDays(-60) };
            var owner2 = new User { FullName = "Sara Owner", Email = "sara@test.com", PhoneNumber = "0792222222", PasswordHash = defaultPasswordHash, RoleId = ownerRoleId, OwnerSince = DateTime.UtcNow.AddDays(-50) };
            var owner3 = new User { FullName = "Omar Owner", Email = "omar@test.com", PhoneNumber = "0793333333", PasswordHash = defaultPasswordHash, RoleId = ownerRoleId, OwnerSince = DateTime.UtcNow.AddDays(-40) };

            var backers = new List<User>();
            for (int i = 1; i <= 12; i++)
            {
                backers.Add(new User { FullName = $"Backer {i}", Email = $"backer{i}@test.com", PhoneNumber = $"079555000{i}", PasswordHash = defaultPasswordHash, RoleId = backerRoleId });
            }

            await context.Users.AddRangeAsync(admin, owner1, owner2, owner3);
            await context.Users.AddRangeAsync(backers);
            await context.SaveChangesAsync();

            var categories = new List<Category>
            {
                new Category { Name = "Community" },
                new Category { Name = "Education" },
                new Category { Name = "Health" },
                new Category { Name = "Environment" },
                new Category { Name = "Technology" }
            };
            await context.Categories.AddRangeAsync(categories);
            await context.SaveChangesAsync();

            var campaigns = new List<Campaign>
            {
                new Campaign { OwnerId = owner1.Id, CategoryId = categories[0].Id, Title = "Community Park Cleanup", Summary = "Help us clean the local park.", Story = "Full story here...", Goal = 5000, DurationDays = 30, Status = CampaignStatus.Live, LaunchedAt = DateTime.UtcNow.AddDays(-10), EndDate = DateTime.UtcNow.AddDays(20) },
                new Campaign { OwnerId = owner1.Id, CategoryId = categories[1].Id, Title = "New School Books", Summary = "Books for underprivileged kids.", Story = "Full story here...", Goal = 10000, DurationDays = 45, Status = CampaignStatus.Live, LaunchedAt = DateTime.UtcNow.AddDays(-5), EndDate = DateTime.UtcNow.AddDays(40) },
                new Campaign { OwnerId = owner2.Id, CategoryId = categories[2].Id, Title = "Mobile Health Clinic", Summary = "Bringing healthcare to remote areas.", Story = "Full story here...", Goal = 15000, DurationDays = 60, Status = CampaignStatus.Successful, LaunchedAt = DateTime.UtcNow.AddDays(-70), EndDate = DateTime.UtcNow.AddDays(-10), RaisedAmount = 16000, BackersCount = 50 },
                new Campaign { OwnerId = owner2.Id, CategoryId = categories[3].Id, Title = "Solar Panels for School", Summary = "Clean energy for education.", Story = "Full story here...", Goal = 20000, DurationDays = 30, Status = CampaignStatus.Failed, LaunchedAt = DateTime.UtcNow.AddDays(-45), EndDate = DateTime.UtcNow.AddDays(-15), RaisedAmount = 5000, BackersCount = 10 },
                new Campaign { OwnerId = owner3.Id, CategoryId = categories[4].Id, Title = "AI Learning App", Summary = "An app to help students learn AI.", Story = "Full story here...", Goal = 8000, DurationDays = 20, Status = CampaignStatus.PendingReview, SubmittedAt = DateTime.UtcNow.AddDays(-1) },
                new Campaign { OwnerId = owner3.Id, CategoryId = categories[0].Id, Title = "Food Bank Drive", Summary = "Feeding the homeless.", Story = "Full story here...", Goal = 3000, DurationDays = 15, Status = CampaignStatus.Draft },
                new Campaign { OwnerId = owner1.Id, CategoryId = categories[1].Id, Title = "Coding Bootcamp", Summary = "Free coding classes for youth.", Story = "Full story here...", Goal = 6000, DurationDays = 30, Status = CampaignStatus.Rejected, DecisionReason = "Story needs more details." },
                new Campaign { OwnerId = owner2.Id, CategoryId = categories[2].Id, Title = "Mental Health Awareness", Summary = "Workshops for schools.", Story = "Full story here...", Goal = 4000, DurationDays = 25, Status = CampaignStatus.Cancelled, DecisionReason = "Violation of terms." },
                new Campaign { OwnerId = owner3.Id, CategoryId = categories[3].Id, Title = "Tree Planting Initiative", Summary = "Planting 1000 trees.", Story = "Full story here...", Goal = 2000, DurationDays = 40, Status = CampaignStatus.Live, LaunchedAt = DateTime.UtcNow.AddDays(-2), EndDate = DateTime.UtcNow.AddDays(38) },
                new Campaign { OwnerId = owner1.Id, CategoryId = categories[4].Id, Title = "VR for Education", Summary = "Virtual reality in classrooms.", Story = "Full story here...", Goal = 12000, DurationDays = 50, Status = CampaignStatus.Live, LaunchedAt = DateTime.UtcNow.AddDays(-20), EndDate = DateTime.UtcNow.AddDays(30) }
            };
            await context.Campaigns.AddRangeAsync(campaigns);
            await context.SaveChangesAsync();

            var tiers = new List<RewardTier>
            {
                new RewardTier { CampaignId = campaigns[0].Id, Title = "Bronze", Description = "Thank you email", MinAmount = 10, Limit = 100, ClaimedCount = 5 },
                new RewardTier { CampaignId = campaigns[0].Id, Title = "Silver", Description = "T-shirt", MinAmount = 50, Limit = 50, ClaimedCount = 2 },
                new RewardTier { CampaignId = campaigns[0].Id, Title = "Gold", Description = "Shoutout on social media", MinAmount = 100, Limit = null, ClaimedCount = 1 },
                new RewardTier { CampaignId = campaigns[1].Id, Title = "Supporter", Description = "Name in credits", MinAmount = 20, Limit = 200, ClaimedCount = 10 }
            };
            await context.RewardTiers.AddRangeAsync(tiers);
            await context.SaveChangesAsync();

            var random = new Random();
            var pledges = new List<Pledge>();

            for (int i = 0; i < 20; i++)
            {
                pledges.Add(new Pledge { CampaignId = campaigns[2].Id, BackerId = backers[random.Next(0, 12)].Id, Amount = random.Next(50, 500), Status = PledgeStatus.Paid, PaidAt = DateTime.UtcNow.AddDays(-60), GatewayReference = Guid.NewGuid().ToString(), CaptureId = Guid.NewGuid().ToString() });
            }

            for (int i = 0; i < 40; i++)
            {
                int campaignIdx = new[] { 0, 1, 8, 9 }[random.Next(0, 4)];
                pledges.Add(new Pledge { CampaignId = campaigns[campaignIdx].Id, BackerId = backers[random.Next(0, 12)].Id, Amount = random.Next(10, 200), Status = PledgeStatus.Paid, PaidAt = DateTime.UtcNow.AddDays(-random.Next(1, 10)), GatewayReference = Guid.NewGuid().ToString(), CaptureId = Guid.NewGuid().ToString() });
            }

            for (int i = 0; i < 5; i++)
            {
                pledges.Add(new Pledge { CampaignId = campaigns[3].Id, BackerId = backers[random.Next(0, 12)].Id, Amount = random.Next(50, 200), Status = PledgeStatus.Refunded, PaidAt = DateTime.UtcNow.AddDays(-40), RefundedAt = DateTime.UtcNow.AddDays(-14), GatewayReference = Guid.NewGuid().ToString(), CaptureId = Guid.NewGuid().ToString(), RefundReference = Guid.NewGuid().ToString() });
            }

            await context.Pledges.AddRangeAsync(pledges);
            await context.SaveChangesAsync();
        }
    }
}