using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NextUp.API.Interfaces;
using NextUp.API.Models.Domain;

namespace NextUp.API.Controllers
{
    [Authorize]
    public class ProfilesController : BaseApiController
    {
        private readonly IUnitOfWork _unitOfWork;

        public ProfilesController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<UserProfile>> GetProfile(string id)
        {
            throw new NotImplementedException();
        }
    }
}
