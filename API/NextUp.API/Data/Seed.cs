using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using NextUp.API.Models.Domain;

namespace NextUp.API.Data
{
    public class Seed
    {
        public static async Task SeedData(UserManager<AppUser> userManager, RoleManager<IdentityRole> roleManager)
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
                UserProfile = new UserProfile
                {
                    DisplayName = "NextUpAdmin",
                    Description = "This is your friendly neighborhood Admin."
                }
            };

            await userManager.CreateAsync(admin, "Pa$$w0rd");
            await userManager.AddToRolesAsync(admin, ["Admin", "Moderator"]);
        }
    }
}
