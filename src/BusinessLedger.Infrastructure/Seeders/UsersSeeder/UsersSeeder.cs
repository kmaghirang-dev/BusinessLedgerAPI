using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using BusinessLedger.Domain.Constants;
using BusinessLedger.Domain.Entities;
using BusinessLedger.Infrastructure.Persistence;

namespace BusinessLedger.Infrastructure.Seeders.UsersSeeder
{
    internal class UsersSeeder(
        MyApplicationDbContext dbContext,
        IPasswordHasher<User> passwordHasher,
        IConfiguration configuration,
        ILogger<UsersSeeder> logger) : IUsersSeeder
    {
        // Not seeded: this existing account is copied as-is from the source database (UserSync:SourceDatabase).
        private const string UnlimitedAccessEmail = "kev.maghirang@gmail.com";

        public async Task Seed()
        {
            if (await dbContext.Database.CanConnectAsync())
            {
                await SeedDefaultUsersAsync();
                await CopyUnlimitedAccessUserAsync();
            }
        }

        // Each missing account is added on its own, so new seed users also reach existing databases.
        private async Task SeedDefaultUsersAsync()
        {
            var users = new List<User>
            {
                CreateUser("user1@example.com", "user123"),
                CreateUser("user2@example.com", "user123"),
            };

            var existingEmails = dbContext.Users.Select(x => x.NormalizedEmail).ToHashSet();
            var newUsers = users.Where(x => !existingEmails.Contains(x.NormalizedEmail)).ToList();
            if (newUsers.Count == 0) return;

            var userRole = dbContext.Roles.FirstOrDefault(x => x.Name == UserRoles.User);

            dbContext.Users.AddRange(newUsers);

            if (userRole != null)
            {
                foreach (var user in newUsers)
                {
                    dbContext.UserRoles.Add(new IdentityUserRole<string>
                    {
                        UserId = user.Id,
                        RoleId = userRole.Id
                    });
                }
            }

            await dbContext.SaveChangesAsync();
        }

        // Direct database-to-database copy: the same Id, password hash and security stamp, so the existing password keeps working.
        // Roles are matched by name because role ids differ between the databases; SuperAdmin is always granted (unlimited access).
        private async Task CopyUnlimitedAccessUserAsync()
        {
            var sourceDatabase = configuration["UserSync:SourceDatabase"];
            if (string.IsNullOrWhiteSpace(sourceDatabase)) return;

            if (!Regex.IsMatch(sourceDatabase, "^[A-Za-z0-9_]+$"))
                throw new InvalidOperationException("UserSync:SourceDatabase must be a plain database name.");

            var sourceExists = await dbContext.Database
                .SqlQuery<int>($"SELECT COUNT(*) AS [Value] FROM sys.databases WHERE name = {sourceDatabase}")
                .SingleAsync();

            if (sourceExists == 0)
            {
                logger.LogWarning("Source database {database} not found; {email} was not copied.", sourceDatabase, UnlimitedAccessEmail);
                return;
            }

            var source = $"[{sourceDatabase}].dbo";
            var sql = $@"
INSERT INTO dbo.AspNetUsers (Id, DateOfBirth, Nationality, UserName, NormalizedUserName, Email, NormalizedEmail, EmailConfirmed,
    PasswordHash, SecurityStamp, ConcurrencyStamp, PhoneNumber, PhoneNumberConfirmed, TwoFactorEnabled, LockoutEnd, LockoutEnabled, AccessFailedCount)
SELECT s.Id, s.DateOfBirth, s.Nationality, s.UserName, s.NormalizedUserName, s.Email, s.NormalizedEmail, s.EmailConfirmed,
    s.PasswordHash, s.SecurityStamp, s.ConcurrencyStamp, s.PhoneNumber, s.PhoneNumberConfirmed, s.TwoFactorEnabled, s.LockoutEnd, s.LockoutEnabled, s.AccessFailedCount
FROM {source}.AspNetUsers s
WHERE s.NormalizedEmail = @email
    AND NOT EXISTS (SELECT 1 FROM dbo.AspNetUsers t WHERE t.Id = s.Id OR t.NormalizedEmail = s.NormalizedEmail);

INSERT INTO dbo.AspNetUserRoles (UserId, RoleId)
SELECT DISTINCT t.Id, tr.Id
FROM dbo.AspNetUsers t
JOIN {source}.AspNetUsers su ON su.NormalizedEmail = t.NormalizedEmail
JOIN {source}.AspNetUserRoles sur ON sur.UserId = su.Id
JOIN {source}.AspNetRoles sr ON sr.Id = sur.RoleId
JOIN dbo.AspNetRoles tr ON tr.NormalizedName = sr.NormalizedName
WHERE t.NormalizedEmail = @email
    AND NOT EXISTS (SELECT 1 FROM dbo.AspNetUserRoles x WHERE x.UserId = t.Id AND x.RoleId = tr.Id);

INSERT INTO dbo.AspNetUserRoles (UserId, RoleId)
SELECT t.Id, tr.Id
FROM dbo.AspNetUsers t
JOIN dbo.AspNetRoles tr ON tr.NormalizedName = @superAdmin
WHERE t.NormalizedEmail = @email
    AND NOT EXISTS (SELECT 1 FROM dbo.AspNetUserRoles x WHERE x.UserId = t.Id AND x.RoleId = tr.Id);";

            await dbContext.Database.ExecuteSqlRawAsync(sql,
                new SqlParameter("@email", UnlimitedAccessEmail.ToUpperInvariant()),
                new SqlParameter("@superAdmin", UserRoles.SuperAdmin.ToUpperInvariant()));
        }

        private User CreateUser(string email, string password)
        {
            var user = new User
            {
                UserName = email,
                NormalizedUserName = email.ToUpperInvariant(),
                Email = email,
                NormalizedEmail = email.ToUpperInvariant(),
                EmailConfirmed = true,
                SecurityStamp = Guid.NewGuid().ToString(),
                ConcurrencyStamp = Guid.NewGuid().ToString()
            };

            user.PasswordHash = passwordHasher.HashPassword(user, password);

            return user;
        }
    }
}
