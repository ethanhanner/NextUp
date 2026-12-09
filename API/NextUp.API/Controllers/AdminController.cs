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
        [HttpGet("get-age-ratings")]
        public async Task<ActionResult<IReadOnlyList<AgeRatingDto>>> GetAgeRatings()
        {
            var ageRatings = await _unitOfWork.AgeRatingRepository.GetAllAsync();
            List<AgeRatingDto> dtos = [];
            foreach (var rating in ageRatings)
            {
                var dto = new AgeRatingDto
                {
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
