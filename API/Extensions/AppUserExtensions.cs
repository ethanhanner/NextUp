using API.Interfaces;
using API.Models.Domain;
using API.Models.DTO.Auth;

namespace API.Extensions
{
    public static class AppUserExtensions
    {
        public static async Task<UserDto> ToDto(this AppUser user, IJwtTokenService jwtTokenService)
        {
            return new UserDto
            {
                Id = user.Id,
                UserName = user.UserName!,
                Description = user.Profile?.Description ?? "",
                HasAddedFirstGame = user.Profile?.HasAddedFirstGame ?? false,
                ImageUrl = user.Profile?.ProfileImage?.FileName ?? "",
                Token = await jwtTokenService.CreateToken(user)
            };
        }
    }
}
