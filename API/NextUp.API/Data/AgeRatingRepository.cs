using Microsoft.EntityFrameworkCore;
using NextUp.API.Interfaces;
using NextUp.API.Models.Domain;

namespace NextUp.API.Data
{
    public class AgeRatingRepository : IAgeRatingRepository
    {
        private readonly ApplicationDbContext _context;

        public AgeRatingRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public void AddAgeRating(AgeRating ageRating)
        {
            _context.AgeRatings.Add(ageRating);
        }

        public async Task<AgeRating?> GetAgeRatingById(int id)
        {
            return await _context.AgeRatings
                .Include(i => i.Image)
                .SingleOrDefaultAsync(i => i.Id == id);
        }

        public async Task<AgeRating?> GetAgeRatingByIGDBId(int igdbId)
        {
            return await _context.AgeRatings
                .Include(i => i.Image)
                .SingleOrDefaultAsync(i => i.IGDBId == igdbId);
        }

        public async Task<IReadOnlyList<AgeRating>> GetAllAsync()
        {
            return await _context.AgeRatings
                .Include(i => i.Image)
                .ToListAsync();
        }

        public void Update(AgeRating ageRating)
        {
            _context.Entry(ageRating).State = EntityState.Modified;
        }
    }
}
