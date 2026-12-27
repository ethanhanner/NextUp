using API.Interfaces;
using API.Models.DTO.Dashboard;

namespace API.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly IUnitOfWork _unitOfWork;

        public DashboardService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<DashboardDto> GetDashboardAsync(string userId)
        {
            var userName = _unitOfWork.UserRepository.GetUserNameAsync(userId);
            var stats = _unitOfWork.BacklogRepository.GetBacklogStatsAsync(userId);

            throw new NotImplementedException();
        }
    }
}
