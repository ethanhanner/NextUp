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

        public void Update(AgeRating ageRating)
        {
            _context.Entry(ageRating).State = EntityState.Modified;
        }
    }
}
