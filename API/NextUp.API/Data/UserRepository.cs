using Microsoft.EntityFrameworkCore;
using NextUp.API.Interfaces;
using NextUp.API.Models.Domain;

namespace NextUp.API.Data
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _context;

        public UserRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<AppUser?> GetUserWithProfileByUsernameAsync(string username)
        {
            return await _context.Users
                .Include(u => u.UserProfile)
                .ThenInclude(p => p.ProfileImage)
                .SingleOrDefaultAsync(u => u.UserName == username);
        }

        public async Task<AppUser?> GetUserWithProfileByRefreshTokenAsync(string refreshToken)
        {
            return await _context.Users
                .Include(u => u.UserProfile)
                .ThenInclude(p => p.ProfileImage)
                .SingleOrDefaultAsync(u => u.RefreshToken == refreshToken && u.RefreshTokenExpiry > DateTime.UtcNow);
        }

        public void Update(UserProfile userProfile)
        {
            _context.Entry(userProfile).State = EntityState.Modified;
        }
    }
}
