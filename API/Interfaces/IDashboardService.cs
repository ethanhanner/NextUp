using API.Models.DTO.Dashboard;

namespace API.Interfaces
{
    public interface IDashboardService
    {
        Task<DashboardDto> GetDashboardAsync(string userId);
    }
}
