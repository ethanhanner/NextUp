using API.Extensions;
using API.Interfaces;
using API.Models.Domain;
using API.Models.DTO.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API.Controllers
{
    public class AuthController : BaseApiController
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly IJwtTokenService _jwtTokenService;
        private readonly IUnitOfWork _unitOfWork;

        public AuthController(UserManager<AppUser> userManager, IJwtTokenService jwtTokenService, IUnitOfWork unitOfWork)
        {
            _userManager = userManager;
            _jwtTokenService = jwtTokenService;
            _unitOfWork = unitOfWork;
        }

        [HttpPost("login")]
        public async Task<ActionResult<UserDto>> Login(LoginDto loginDto)
        {
            var user = await _unitOfWork.UserRepository.GetUserWithProfileByUsernameAsync(loginDto.UserName);
            if (user == null) return Unauthorized("Invalid username or password. Please check your credentials and try again.");
            if (user.Profile == null) return NotFound("User profile not found.");

            var result = await _userManager.CheckPasswordAsync(user, loginDto.Password);
            if (!result) return Unauthorized("Invalid username or password. Please check your credentials and try again.");

            await SetRefreshTokenCookie(user);
            return await user.ToDto(_jwtTokenService);
        }

        [Authorize]
        [HttpPost("logout")]
        public async Task<ActionResult> Logout()
        {
            await _userManager.Users.Where(x => x.Id == User.GetUserId())
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(x => x.RefreshToken, _ => null)
                    .SetProperty(x => x.RefreshTokenExpiry, _ => null)
                );
            Response.Cookies.Delete("refreshToken");
            return Ok();
        }

        [HttpPost("refresh-token")]
        public async Task<ActionResult<UserDto>> RefreshToken()
        {
            var refreshToken = Request.Cookies["refreshToken"];
            if (refreshToken == null) return NoContent();

            var user = await _unitOfWork.UserRepository.GetUserWithProfileByRefreshTokenAsync(refreshToken);
            if (user == null) return Unauthorized();
            if (user.Profile == null) return NotFound("User profile not found.");

            await SetRefreshTokenCookie(user);
            return await user.ToDto(_jwtTokenService);
        }

        [HttpPost("register")]
        public async Task<ActionResult<UserDto>> Register(RegisterDto registerDto)
        {
            var user = new AppUser
            {
                Email = registerDto.Email,
                UserName = registerDto.UserName,
                Profile = new Profile { }
            };

            var result = await _userManager.CreateAsync(user, registerDto.Password);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    switch (error.Code)
                    {
                        case "DuplicateEmail":
                            ModelState.AddModelError(nameof(registerDto.Email), "There is already an account associated with that email address.");
                            break;

                        case "DuplicateUserName":
                            ModelState.AddModelError(nameof(registerDto.UserName), "That username is already taken, please choose another.");
                            break;

                        default:
                            ModelState.AddModelError("identity", error.Description);
                            break;
                    }
                }
                return ValidationProblem();
            }

            await _userManager.AddToRoleAsync(user, "Member");
            await SetRefreshTokenCookie(user);
            return await user.ToDto(_jwtTokenService);
        }

        private async Task SetRefreshTokenCookie(AppUser user)
        {
            var refreshToken = _jwtTokenService.GenerateRefreshToken();
            user.RefreshToken = refreshToken;
            user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(7);
            await _userManager.UpdateAsync(user);

            var cookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = DateTime.UtcNow.AddDays(7)
            };

            Response.Cookies.Append("refreshToken", refreshToken, cookieOptions);
        }
    }
}
