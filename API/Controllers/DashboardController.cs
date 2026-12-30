using API.Extensions;
using API.Interfaces;
using API.Models.DTO.Dashboard;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Authorize]
    public class DashboardController : BaseApiController
    {
        private readonly IDashboardService _dashboardService;

        public DashboardController(IDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        [HttpGet]
        public async Task<ActionResult<DashboardDto>> GetDashboard()
        {
            string userId = User.GetUserId();
            var dashboard = await _dashboardService.GetDashboardAsync(userId);
            return Ok(dashboard);
        }
    }
}
