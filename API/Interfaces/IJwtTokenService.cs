using API.Models.Domain;

namespace API.Interfaces
{
    public interface IJwtTokenService
    {
        Task<string> CreateToken(AppUser user);
        string GenerateRefreshToken();
    }
}
