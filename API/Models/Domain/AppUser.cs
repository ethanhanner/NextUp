using Microsoft.AspNetCore.Identity;

namespace API.Models.Domain
{
    public class AppUser : IdentityUser
    {
        public string? RefreshToken { get; set; }
        public DateTime? RefreshTokenExpiry { get; set; }
        public Profile Profile { get; set; } = null!;
    }
}
