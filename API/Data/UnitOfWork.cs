using API.Data.Repository;
using API.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace API.Data
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;
        public IUserRepository UserRepository { get; private set; }
        public IGameRepository GameRepository { get; private set; }
        public IBacklogRepository BacklogRepository { get; private set; }
        public IReviewRepository ReviewRepository { get; private set; }

        public UnitOfWork(AppDbContext context)
        {
            _context = context;
            UserRepository = new UserRepository(_context);
            GameRepository = new GameRepository(_context);
            BacklogRepository = new BacklogRepository(_context);
            ReviewRepository = new ReviewRepository(_context);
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
