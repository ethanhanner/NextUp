using NextUp.API.Models.Domain;

namespace NextUp.API.Interfaces
{
    public interface IAgeRatingRepository
    {
        void Update(AgeRating ageRating);
        void AddAgeRating(AgeRating ageRating);
        Task<AgeRating?> GetAgeRatingById(int id);
        Task<AgeRating?> GetAgeRatingByIGDBId(int igdbId);
        Task<IReadOnlyList<AgeRating>> GetAllAsync();
    }
}
