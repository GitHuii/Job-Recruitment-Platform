using System.Threading.Tasks;
using JobRecruitment.API.DTOs.Dashboard;

namespace JobRecruitment.API.Services.Interfaces
{
    public interface IDashboardService
    {
        Task<CandidateDashboardResponse> GetCandidateDashboardAsync();
        Task<EmployerDashboardResponse> GetEmployerDashboardAsync();
        Task<AdminDashboardResponse> GetAdminDashboardAsync();
    }
}
