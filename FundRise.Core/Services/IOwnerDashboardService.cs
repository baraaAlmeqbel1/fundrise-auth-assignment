using FundRise.Core.DTOs.OwnerDashboard;

namespace FundRise.Core.Services
{
    public interface IOwnerDashboardService
    {
        Task<OwnerDashboardDto> GetOwnerDashboardAsync(int ownerId);
    }
}