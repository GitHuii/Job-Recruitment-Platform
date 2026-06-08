using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using JobRecruitment.API.DTOs;
using JobRecruitment.API.Services.Interfaces;

namespace JobRecruitment.API.Controllers
{
    [ApiController]
    [Route("api/dashboard")]
    [Authorize]
    public class DashboardController : ControllerBase
    {
        private readonly IDashboardService _dashboardService;

        public DashboardController(IDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        /// <summary>GET /api/dashboard/candidate</summary>
        [HttpGet("candidate")]
        [Authorize(Policy = "CandidateOnly")]
        public async Task<IActionResult> GetCandidateDashboard()
        {
            var result = await _dashboardService.GetCandidateDashboardAsync();
            return Ok(ApiResponse<object>.Ok(result));
        }

        /// <summary>GET /api/dashboard/employer</summary>
        [HttpGet("employer")]
        [Authorize(Policy = "EmployerOnly")]
        public async Task<IActionResult> GetEmployerDashboard()
        {
            var result = await _dashboardService.GetEmployerDashboardAsync();
            return Ok(ApiResponse<object>.Ok(result));
        }

        /// <summary>GET /api/dashboard/admin</summary>
        [HttpGet("admin")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> GetAdminDashboard()
        {
            var result = await _dashboardService.GetAdminDashboardAsync();
            return Ok(ApiResponse<object>.Ok(result));
        }
    }
}
