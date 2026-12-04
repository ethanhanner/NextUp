using NextUp.API.Models.Domain;

namespace NextUp.API.Interfaces
{
    public interface IUserRepository
    {
        void Update(UserProfile userProfile);
        Task<AppUser?> GetUserWithProfileByUsernameAsync(string username);
        Task<AppUser?> GetUserWithProfileByRefreshTokenAsync(string refreshToken);
    }
}
