
using FundRise.Core.Entities;
using FundRise.Core.Enums;
using FundRise.Infra.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace FundRise.Infra
{
    public static class DbSeeder
    {
        // Passwords for newly created accounts only.
        private const string AdminPassword = "Password123!";
        private const string SeedUsersPassword = "SeedTest@2026";

        public static async Task SeedAsync(AppDbContext context)
        {
            // 1. Ensure roles exist.
            var roleNames = new[] { "Admin", "CampaignOwner", "Backer" };

            foreach (var roleName in roleNames)
            {
                if (!await context.Roles.AnyAsync(r => r.Name == roleName))
                {
                    context.Roles.Add(new Role { Name = roleName });
                }
            }

            await context.SaveChangesAsync();

            var adminRoleId = await context.Roles
                .Where(r => r.Name == "Admin")
                .Select(r => r.Id)
                .FirstAsync();

            var ownerRoleId = await context.Roles
                .Where(r => r.Name == "CampaignOwner")
                .Select(r => r.Id)
                .FirstAsync();

            var backerRoleId = await context.Roles
                .Where(r => r.Name == "Backer")
                .Select(r => r.Id)
                .FirstAsync();

            var passwordHasher = new PasswordHasher<User>();

            // 2. Create the admin ONLY if it does not already exist.
            // Existing admin password is never overwritten.
            var admin = await context.Users
                .FirstOrDefaultAsync(u => u.Email == "admin@fundrise.com");

            if (admin == null)
            {
                admin = new User
                {
                    FullName = "System Admin",
                    Email = "admin@fundrise.com",
                    PhoneNumber = "0790000000",
                    RoleId = adminRoleId,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };

                admin.PasswordHash =
                    passwordHasher.HashPassword(admin, AdminPassword);

                context.Users.Add(admin);
                await context.SaveChangesAsync();
            }

            // 3. Ensure the five categories exist.
            var categoryNames = new[]
            {
                "Community",
                "Education",
                "Health",
                "Environment",
                "Technology"
            };

            foreach (var name in categoryNames)
            {
                if (!await context.Categories.AnyAsync(c => c.Name == name))
                {
                    context.Categories.Add(new Category { Name = name });
                }
            }

            await context.SaveChangesAsync();

            // 4. Create enough Campaign Owners.
            // Existing users are not assigned new passwords.
            var ownerCount = await context.Users
                .CountAsync(u => u.RoleId == ownerRoleId);

            var ownerNumber = 1;

            while (ownerCount < 3)
            {
                var email = $"seed.owner{ownerNumber}@fundrise.com";

                if (!await context.Users.AnyAsync(u => u.Email == email))
                {
                    var user = new User
                    {
                        FullName = $"Seed Owner {ownerNumber}",
                        Email = email,
                        PhoneNumber = $"0798800{ownerNumber:D4}",
                        RoleId = ownerRoleId,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow.AddDays(-ownerNumber * 10),
                        OwnerSince = DateTime.UtcNow.AddDays(-ownerNumber * 10)
                    };

                    user.PasswordHash =
                        passwordHasher.HashPassword(user, SeedUsersPassword);

                    context.Users.Add(user);
                    ownerCount++;
                }

                ownerNumber++;
            }

            // 5. Create enough Backers.
            var backerCount = await context.Users
                .CountAsync(u => u.RoleId == backerRoleId);

            var backerNumber = 1;

            while (backerCount < 12)
            {
                var email = $"seed.backer{backerNumber}@fundrise.com";

                if (!await context.Users.AnyAsync(u => u.Email == email))
                {
                    var user = new User
                    {
                        FullName = $"Seed Backer {backerNumber}",
                        Email = email,
                        PhoneNumber = $"0797700{backerNumber:D4}",
                        RoleId = backerRoleId,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow.AddDays(-backerNumber)
                    };

                    user.PasswordHash =
                        passwordHasher.HashPassword(user, SeedUsersPassword);

                    context.Users.Add(user);
                    backerCount++;
                }

                backerNumber++;
            }

            await context.SaveChangesAsync();

            var owners = await context.Users
                .Where(u => u.RoleId == ownerRoleId)
                .OrderBy(u => u.Id)
                .ToListAsync();

            var backers = await context.Users
                .Where(u => u.RoleId == backerRoleId)
                .OrderBy(u => u.Id)
                .ToListAsync();

            var categories = await context.Categories
                .OrderBy(c => c.Id)
                .ToListAsync();

            var now = DateTime.UtcNow;

            // 6. Create ten sample campaigns if they do not already exist.
            var samples = new[]
            {
                new { Title = "Community Park Cleanup", Category = "Community", Status = CampaignStatus.Live, Goal = 5000m },
                new { Title = "School Books Project", Category = "Education", Status = CampaignStatus.Live, Goal = 10000m },
                new { Title = "Mobile Health Clinic", Category = "Health", Status = CampaignStatus.Successful, Goal = 15000m },
                new { Title = "Solar Panels for Schools", Category = "Environment", Status = CampaignStatus.Failed, Goal = 20000m },
                new { Title = "AI Learning Application", Category = "Technology", Status = CampaignStatus.PendingReview, Goal = 8000m },
                new { Title = "Community Food Bank", Category = "Community", Status = CampaignStatus.Draft, Goal = 3000m },
                new { Title = "Youth Coding Bootcamp", Category = "Education", Status = CampaignStatus.Rejected, Goal = 6000m },
                new { Title = "Mental Health Awareness", Category = "Health", Status = CampaignStatus.Cancelled, Goal = 4000m },
                new { Title = "Tree Planting Initiative", Category = "Environment", Status = CampaignStatus.Live, Goal = 2000m },
                new { Title = "VR in Education", Category = "Technology", Status = CampaignStatus.Live, Goal = 12000m }
            };

            foreach (var sample in samples)
            {
                if (await context.Campaigns.AnyAsync(c => c.Title == sample.Title))
                    continue;

                var category = categories.First(c => c.Name == sample.Category);
                var index = Array.IndexOf(samples, sample);

                var launched =
                    sample.Status == CampaignStatus.Live ||
                    sample.Status == CampaignStatus.Successful ||
                    sample.Status == CampaignStatus.Failed;

                var campaign = new Campaign
                {
                    OwnerId = owners[index % owners.Count].Id,
                    CategoryId = category.Id,
                    Title = sample.Title,
                    Summary = $"Support our project: {sample.Title}.",
                    Story = $"This campaign aims to make a positive impact through {sample.Title}.",
                    Goal = sample.Goal,
                    DurationDays = 30,
                    Status = sample.Status,
                    CreatedAt = now.AddDays(-60 + index),
                    SubmittedAt = sample.Status != CampaignStatus.Draft
                        ? now.AddDays(-55 + index)
                        : null,
                    LaunchedAt = launched ? now.AddDays(-40 + index) : null,
                    EndDate = launched
                        ? now.AddDays(sample.Status == CampaignStatus.Live ? 20 : -5)
                        : null,
                    ClosedAt =
                        sample.Status == CampaignStatus.Successful ||
                        sample.Status == CampaignStatus.Failed
                            ? now.AddDays(-5)
                            : null,
                    RaisedAmount = 0,
                    BackersCount = 0,
                    DecisionReason = sample.Status == CampaignStatus.Rejected
                        ? "Please provide more campaign details."
                        : null
                };

                context.Campaigns.Add(campaign);
            }

            await context.SaveChangesAsync();

            var sampleTitles = samples.Select(s => s.Title).ToArray();

            var seededCampaigns = await context.Campaigns
                .Where(c => sampleTitles.Contains(c.Title))
                .ToListAsync();

            // 7. Add reward tiers if a sample campaign has none.
            foreach (var campaign in seededCampaigns)
            {
                if (!await context.RewardTiers.AnyAsync(t => t.CampaignId == campaign.Id))
                {
                    context.RewardTiers.AddRange(
                        new RewardTier
                        {
                            CampaignId = campaign.Id,
                            Title = "Supporter",
                            Description = "Thank you for supporting this campaign.",
                            MinAmount = 10,
                            Limit = 100,
                            ClaimedCount = 0
                        },
                        new RewardTier
                        {
                            CampaignId = campaign.Id,
                            Title = "Premium Supporter",
                            Description = "A special thank-you for your contribution.",
                            MinAmount = 50,
                            Limit = 50,
                            ClaimedCount = 0
                        });
                }
            }

            await context.SaveChangesAsync();

            // 8. Add updates to Live and Successful sample campaigns.
            foreach (var campaign in seededCampaigns.Where(c =>
                c.Status == CampaignStatus.Live ||
                c.Status == CampaignStatus.Successful))
            {
                if (!await context.CampaignUpdates.AnyAsync(u => u.CampaignId == campaign.Id))
                {
                    context.CampaignUpdates.Add(new CampaignUpdate
                    {
                        CampaignId = campaign.Id,
                        Title = "Project Progress",
                        Text = $"We are making progress on {campaign.Title}. Thank you for your support!",
                        CreatedAt = now.AddDays(-2)
                    });
                }
            }

            await context.SaveChangesAsync();

            // 9. Create ten sample paid pledges for each of six months.
            // GatewayReference is unique and prevents duplicate seed pledges.
            var eligibleCampaigns = seededCampaigns
                .Where(c =>
                    c.Status == CampaignStatus.Live ||
                    c.Status == CampaignStatus.Successful)
                .OrderBy(c => c.Id)
                .ToList();

            if (eligibleCampaigns.Count == 0)
            {
                throw new InvalidOperationException(
                    "No eligible sample campaigns were found for sample pledges.");
            }

            var monthStart = new DateTime(
                now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc);

            for (var monthOffset = 0; monthOffset < 6; monthOffset++)
            {
                var month = monthStart.AddMonths(-monthOffset);

                for (var i = 1; i <= 10; i++)
                {
                    var gatewayReference =
                        $"SEED-PLEDGE-{month:yyyyMM}-{i:D2}";

                    if (await context.Pledges.AnyAsync(
                        p => p.GatewayReference == gatewayReference))
                    {
                        continue;
                    }

                    var campaignIndex = (monthOffset * 10 + i - 1)
                        % eligibleCampaigns.Count;

                    var backerIndex = (monthOffset * 10 + i - 1)
                        % backers.Count;

                    // Keep the seeded date within the current date.
                    var paidAt = month.AddDays(i - 1);

                    if (paidAt > now)
                        paidAt = now;

                    context.Pledges.Add(new Pledge
                    {
                        CampaignId = eligibleCampaigns[campaignIndex].Id,
                        BackerId = backers[backerIndex].Id,
                        Amount = 10 + (i * 5),
                        Status = PledgeStatus.Paid,
                        GatewayReference = gatewayReference,
                        CaptureId = $"SEED-CAPTURE-{month:yyyyMM}-{i:D2}",
                        CreatedAt = paidAt,
                        PaidAt = paidAt
                    });
                }
            }

            await context.SaveChangesAsync();

            // 10. Recalculate totals for sample campaigns from paid pledges.
            foreach (var campaign in seededCampaigns)
            {
                var paidPledges = await context.Pledges
                    .Where(p =>
                        p.CampaignId == campaign.Id &&
                        p.Status == PledgeStatus.Paid)
                    .ToListAsync();

                campaign.RaisedAmount = paidPledges.Sum(p => p.Amount);
                campaign.BackersCount = paidPledges
                    .Select(p => p.BackerId)
                    .Distinct()
                    .Count();
            }

            await context.SaveChangesAsync();
        }
    }
}
