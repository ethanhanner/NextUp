using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NextUp.API.Extensions;
using NextUp.API.Interfaces;
using NextUp.API.Models.Domain;
using NextUp.API.Models.DTO;

namespace NextUp.API.Controllers
{
    public class AdminController : BaseApiController
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IUploadService _uploadService;

        public AdminController(IUnitOfWork unitOfWork, IUploadService uploadService)
        {
            _unitOfWork = unitOfWork;
            _uploadService = uploadService;
        }

        [Authorize(Policy = "RequireAdminRole")]
        [HttpPost("add-age-rating")]
        public async Task<ActionResult<AgeRatingDto>> AddAgeRating([FromForm]AddAgeRatingDto ratingDto)
        {
            if (await _unitOfWork.AgeRatingRepository.GetAgeRatingByIGDBId(ratingDto.IgdbId) != null)
            {
                return BadRequest("A rating already exists for that IGDB ID");
            }

            var uploadResult = await _uploadService.UploadImageAsync(ratingDto.ImageUpload);
            if (!uploadResult.Success)
            {
                return BadRequest(uploadResult.ErrorMessage);
            }

            var ageRating = new AgeRating
            {
                Rating = ratingDto.Rating,
                IGDBId = ratingDto.IgdbId,
                Image = new Image 
                { 
                    Url = uploadResult.Value! 
                }
            };

            _unitOfWork.AgeRatingRepository.AddAgeRating(ageRating);

            if (!await _unitOfWork.Save())
            {
                _uploadService.DeleteImage(uploadResult.Value!);
                return BadRequest("Error saving new age rating");
            }

            return ageRating.ToDto();
        }

        [Authorize(Policy = "RequireAdminRole")]
        [HttpPut("age-ratings/{id:int}")]
        public async Task<ActionResult<AgeRatingDto>> EditAgeRating(int id, [FromForm]EditAgeRatingDto ratingDto)
        {
            var ageRating = await _unitOfWork.AgeRatingRepository.GetAgeRatingById(id);
            
            if (ageRating == null) return BadRequest("Could not find rating for update");

            if (ageRating.IGDBId != ratingDto.IgdbId)
            {
                if (await _unitOfWork.AgeRatingRepository.GetAgeRatingByIGDBId(ratingDto.IgdbId) != null)
                {
                    return BadRequest("A rating already exists for the IGDB ID you are trying to update to");
                }
            }

            ageRating.Rating = ratingDto.Rating;
            ageRating.IGDBId = ratingDto.IgdbId;

            bool imageUpdated = false;
            string currentImageUrl = ageRating.Image.Url;
            if (ratingDto.ImageUpload != null)
            {
                var uploadResult = await _uploadService.UploadImageAsync(ratingDto.ImageUpload);
                if (!uploadResult.Success)
                {
                    return BadRequest(uploadResult.ErrorMessage);
                }
                ageRating.Image.Url = uploadResult.Value!;
                imageUpdated = true;
            }
            
            _unitOfWork.AgeRatingRepository.Update(ageRating);

            if (await _unitOfWork.Save())
            {
                if (imageUpdated)
                {
                    _uploadService.DeleteImage(currentImageUrl);
                }
                return ageRating.ToDto();
            }

            return BadRequest("Error updating the age rating");
        }

        [Authorize(Policy = "RequireAdminRole")]
        [HttpGet("get-age-ratings")]
        public async Task<ActionResult<IReadOnlyList<AgeRatingDto>>> GetAgeRatings()
        {
            var ageRatings = await _unitOfWork.AgeRatingRepository.GetAllAsync();
            List<AgeRatingDto> dtos = [];
            foreach (var rating in ageRatings)
            {
                var dto = new AgeRatingDto
                {
                    Id = rating.Id,
                    Rating = rating.Rating,
                    IGDBId = rating.IGDBId,
                    ImageUrl = rating.Image.Url
                };
                dtos.Add(dto);
            }
            return Ok(dtos);
        }
    }
}
