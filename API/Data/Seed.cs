using API.Models.Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace API.Data
{
    public class Seed
    {
        public static async Task SeedRolesAndAdmin(UserManager<AppUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            if (await userManager.Users.AnyAsync()) return;

            // Create roles if they don't exist
            var roles = new[] { "Member", "Admin", "Moderator" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            // Create admin account
            var admin = new AppUser
            {
                UserName = "NextUpAdmin",
                Email = "admin@test.com",
                Profile = new Profile
                {
                    Description = "This is your friendly neighborhood Admin."
                }
            };

            await userManager.CreateAsync(admin, "Pa$$w0rd");
            await userManager.AddToRolesAsync(admin, ["Admin", "Moderator"]);
        }

        public static async Task SeedEsrbRatings(AppDbContext context)
        {
            var ratings = new List<EsrbRating>
            {
                new()
                {
                    Abbreviation = "RP",
                    Name = "Rating Pending",
                    IgdbId = 1
                },
                new()
                {
                    Abbreviation = "EC",
                    Name = "Early Childhood",
                    IgdbId = 2
                },
                new()
                {
                    Abbreviation = "E",
                    Name = "Everyone",
                    IgdbId = 3
                },
                new()
                {
                    Abbreviation = "E10+",
                    Name = "Everyone 10+",
                    IgdbId = 4
                },
                new()
                {
                    Abbreviation = "T",
                    Name = "Teen",
                    IgdbId = 5
                },
                new()
                {
                    Abbreviation = "M",
                    Name = "Mature 17+",
                    IgdbId = 6
                },
                new()
                {
                    Abbreviation = "AO",
                    Name = "Adults Only 18+",
                    IgdbId = 7
                }
            };

            // Get existing IGDB IDs
            var existingIds = await context.EsrbRatings.Select(r => r.IgdbId).ToListAsync();

            // Filter out ratings that already exist
            var newRatings = ratings
                .Where(r => !existingIds.Contains(r.IgdbId))
                .ToList();

            if (newRatings.Count == 0) return;

            context.EsrbRatings.AddRange(newRatings);
            await context.SaveChangesAsync();
        }

        public static async Task SeedPlatforms(AppDbContext context)
        {
            var platformData = await File.ReadAllTextAsync("Data/PlatformSeedData.json");
            var platforms = JsonSerializer.Deserialize<List<Platform>>(platformData);

            if (platforms == null)
            {
                Console.WriteLine("No platforms in seed data");
                return;
            }

            // Get existing IGDB IDs
            var existingIds = await context.Platforms.Select(p => p.IgdbId).ToListAsync();

            // Filter out platforms that already exist
            var newPlatforms = platforms
                .Where(p => !existingIds.Contains(p.IgdbId))
                .ToList();

            if (newPlatforms.Count == 0) return;

            context.Platforms.AddRange(newPlatforms);
            await context.SaveChangesAsync();
        }
    }
}
