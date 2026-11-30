using Microsoft.AspNetCore.Identity;

namespace NextUp.API.Models.Domain
{
    public class AppUser : IdentityUser
    {
        public string? RefreshToken { get; set; }
        public DateTime? RefreshTokenExpiry { get; set; }

        public UserProfile UserProfile { get; set; } = null!;
    }
}
