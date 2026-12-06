using Microsoft.EntityFrameworkCore;
using NextUp.API.Interfaces;

namespace NextUp.API.Data
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;
        public IGameRepository GameRepository { get; private set; }
        public IAgeRatingRepository AgeRatingRepository { get; private set; }
        public IUserRepository UserRepository { get; private set; }

        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;
            GameRepository = new GameRepository(_context);
            AgeRatingRepository = new AgeRatingRepository(_context);
            UserRepository = new UserRepository(_context);
        }

        public async Task<bool> Save()
        {
            try
            {
                return await _context.SaveChangesAsync() > 0;
            }
            catch (DbUpdateException ex)
            {
                throw new Exception("An error occurred while saving changes", ex);
            }
        }

        public bool HasChanges()
        {
            return _context.ChangeTracker.HasChanges();
        }
    }
}
