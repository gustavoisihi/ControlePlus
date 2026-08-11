using ControlePlus.Models.Dtos;

namespace ControlePlus.Services.Dashboards
{
    public interface IDashboardService
    {
        Task<DashboardData> GetResumo();
    }
}
