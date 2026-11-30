using NextUp.API.Models.Domain;

namespace NextUp.API.Interfaces
{
    public interface ITokenService
    {
        Task<string> CreateToken(AppUser user);
        string GenerateRefreshToken();
    }
}
