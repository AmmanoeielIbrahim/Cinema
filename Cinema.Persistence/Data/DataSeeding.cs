using Cinema.Shared.Setting;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Cinema.Persistence.Data
{
    public class DataSeeding(ApplicationDbContext _dbContext, UserManager<User> _userManager,
        RoleManager<IdentityRole<Guid>> _roleManager, IOptions<Admin> _optionsAdmin)
    {
        private readonly List<string> roles = ["Cashier", "User", "Admin"];

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNameCaseInsensitive = true,
            Converters = { new JsonStringEnumConverter() }
        };

        private static readonly string SeedDataPath = Path.Combine(AppContext.BaseDirectory, "Data", "SeedData");

        public async Task Seeding(CancellationToken cancellationToken = default)
        {
            if ((await _dbContext.Database.GetPendingMigrationsAsync(cancellationToken)).Any())
                await _dbContext.Database.MigrateAsync(cancellationToken);

            await SeedingRoles();
            await SeedingAdmin();
            await SeedingUsersFromJson(cancellationToken);
            await SeedEntitiesAsync(_dbContext.Movies, "movies.json", cancellationToken);
            await SeedEntitiesAsync(_dbContext.Halls, "halls.json", cancellationToken);
            await SeedEntitiesAsync(_dbContext.Seats, "seats.json", cancellationToken);
            await SeedEntitiesAsync(_dbContext.Showtimes, "showtimes.json", cancellationToken);
            await SeedEntitiesAsync(_dbContext.Bookings, "bookings.json", cancellationToken);
            await SeedEntitiesAsync(_dbContext.Tickets, "tickets.json", cancellationToken);
            await SeedEntitiesAsync(_dbContext.Payments, "payments.json", cancellationToken);
            await SeedEntitiesAsync(_dbContext.Reviews, "reviews.json", cancellationToken);
        }

        private async Task SeedEntitiesAsync<T>(DbSet<T> dbSet, string fileName, CancellationToken cancellationToken) where T : class
        {
            if (await dbSet.AnyAsync(cancellationToken))
                return;

            var items = await ReadSeedFileAsync<T>(fileName, cancellationToken);
            if (items.Count == 0)
                return;

            await dbSet.AddRangeAsync(items, cancellationToken);
            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        private static async Task<List<T>> ReadSeedFileAsync<T>(string fileName, CancellationToken cancellationToken)
        {
            var path = Path.Combine(SeedDataPath, fileName);
            if (!File.Exists(path))
                return [];

            await using var stream = File.OpenRead(path);
            return await JsonSerializer.DeserializeAsync<List<T>>(stream, JsonOptions, cancellationToken) ?? [];
        }

        private async Task SeedingUsersFromJson(CancellationToken cancellationToken)
        {
            var users = await ReadSeedFileAsync<UserSeedItem>("users.json", cancellationToken);
            foreach (var item in users)
            {
                if (await _userManager.FindByEmailAsync(item.Email) is not null)
                    continue;

                User user = new()
                {
                    Id = item.Id,
                    FirstName = item.FirstName,
                    LastName = item.LastName,
                    Email = item.Email,
                    EmailConfirmed = true,
                    PhoneNumber = item.PhoneNumber,
                    BirthDate = item.BirthDate,
                    UserName = item.Email
                };

                var createResult = await _userManager.CreateAsync(user, item.Password);
                if (!createResult.Succeeded)
                    throw new InvalidOperationException($"Failed to seed user '{item.Email}': {string.Join(", ", createResult.Errors.Select(e => e.Description))}");

                var addRoleResult = await _userManager.AddToRoleAsync(user, item.Role);
                if (!addRoleResult.Succeeded)
                    throw new InvalidOperationException($"Failed to assign role '{item.Role}' to '{item.Email}': {string.Join(", ", addRoleResult.Errors.Select(e => e.Description))}");
            }
        }

        private sealed record UserSeedItem(
            Guid Id,
            string FirstName,
            string LastName,
            string Email,
            string PhoneNumber,
            DateOnly BirthDate,
            string Password,
            string Role);

        private async Task SeedingRoles()
        {
            foreach (var role in roles)
            {
                if (!await _roleManager.RoleExistsAsync(role))
                {
                    var result = await _roleManager.CreateAsync(new(role));
                    if (!result.Succeeded)
                        throw new InvalidOperationException($"Failed to create role '{role}': {string.Join(", ", result.Errors.Select(e => e.Description))}");
                }
            }
        }

        private async Task SeedingAdmin()
        {
            var admin = _optionsAdmin.Value;
            if (string.IsNullOrWhiteSpace(admin.Email) || string.IsNullOrWhiteSpace(admin.Password))
                return;

            var existing = await _userManager.FindByEmailAsync(admin.Email);
            if (existing is not null)
                return;

            User user = new()
            {
                BirthDate = new DateOnly(2000, 2, 1),
                Email = admin.Email,
                EmailConfirmed = true,
                FirstName = admin.FirstName,
                LastName = admin.LastName,
                PhoneNumber = admin.PhoneNumber,
                UserName = admin.Email
            };

            var createResult = await _userManager.CreateAsync(user, admin.Password);
            if (!createResult.Succeeded)
                throw new InvalidOperationException($"Failed to seed admin: {string.Join(", ", createResult.Errors.Select(e => e.Description))}");

            var addRoleResult = await _userManager.AddToRoleAsync(user, "Admin");
            if (!addRoleResult.Succeeded)
                throw new InvalidOperationException($"Failed to assign Admin role: {string.Join(", ", addRoleResult.Errors.Select(e => e.Description))}");
        }
    }
}