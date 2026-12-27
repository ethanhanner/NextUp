using API.Interfaces;
using API.Models.Domain;
using Microsoft.EntityFrameworkCore;

namespace API.Data.Repository
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _context;

        public UserRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<string> GetUserNameAsync(string userId)
        {
            return await _context.Users
                .AsNoTracking()
                .Where(u => u.Id == userId)
                .Select(u => u.UserName!)
                .SingleAsync();
        }

        public async Task<AppUser?> GetUserWithProfileByRefreshTokenAsync(string refreshToken)
        {
            return await _context.Users
                .Include(p => p.Profile)
                .ThenInclude(p => p.ProfileImage)
                .SingleOrDefaultAsync(u => u.RefreshToken == refreshToken && u.RefreshTokenExpiry > DateTime.UtcNow);
        }

        public async Task<AppUser?> GetUserWithProfileByUsernameAsync(string username)
        {
            return await _context.Users
                .Include(p => p.Profile)
                .ThenInclude(p => p.ProfileImage)
                .SingleOrDefaultAsync(u => u.UserName == username);
        }

        public void Update(Profile profile)
        {
            _context.Entry(profile).State = EntityState.Modified;
        }
    }
}
