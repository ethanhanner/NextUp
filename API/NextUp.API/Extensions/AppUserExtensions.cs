using NextUp.API.Interfaces;
using NextUp.API.Models.Domain;
using NextUp.API.Models.DTO;

namespace NextUp.API.Extensions
{
    public static class AppUserExtensions
    {
        public static async Task<UserDto> ToDto(this AppUser user, ITokenService tokenService)
        {
            return new UserDto
            {
                Id = user.Id,
                UserName = user.UserName!,
                DisplayName = user.UserProfile?.DisplayName ?? "",
                ImageUrl = user.UserProfile?.ProfileImage?.Url ?? "",
                Token = await tokenService.CreateToken(user)
            };
        }
    }
}
