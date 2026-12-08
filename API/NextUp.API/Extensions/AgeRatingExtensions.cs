using NextUp.API.Models.Domain;
using NextUp.API.Models.DTO;

namespace NextUp.API.Extensions
{
    public static class AgeRatingExtensions
    {
        public static AgeRatingDto ToDto(this AgeRating ageRating)
        {
            return new AgeRatingDto
            {
                Id = ageRating.Id,
                Rating = ageRating.Rating,
                IGDBId = ageRating.IGDBId,
                ImageUrl = ageRating.Image.Url
            };
        }
    }
}
