using NextUp.API.Models.Domain;

namespace NextUp.API.Interfaces
{
    public interface IUserRepository
    {
        void Update(UserProfile userProfile);
        Task<AppUser?> GetUserWithProfileAsync(string username);
    }
}
