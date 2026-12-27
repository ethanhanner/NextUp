using API.Models.Domain;

namespace API.Interfaces
{
    public interface IUserRepository
    {
        void Update(Profile profile);
        Task<string> GetUserNameAsync(string userId);
        Task<AppUser?> GetUserWithProfileByUsernameAsync(string username);
        Task<AppUser?> GetUserWithProfileByRefreshTokenAsync(string refreshToken);
    }
}
