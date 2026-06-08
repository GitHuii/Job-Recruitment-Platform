using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using JobRecruitment.API.DTOs;
using JobRecruitment.API.Services.Interfaces;

namespace JobRecruitment.API.Controllers
{
    [ApiController]
    [Route("api/admin")]
    [Authorize(Policy = "AdminOnly")]
    public class AdminController : ControllerBase
    {
        private readonly IAdminService      _adminService;
        private readonly IAuditLogService   _auditLogService;

        public AdminController(IAdminService adminService, IAuditLogService auditLogService)
        {
            _adminService    = adminService;
            _auditLogService = auditLogService;
        }

        // ─── Users ───────────────────────────────────────────────────────────

        [HttpGet("users")]
        public async Task<IActionResult> GetUsers(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? keyword = null,
            [FromQuery] string? role = null,
            [FromQuery] bool? isActive = null)
        {
            var result = await _adminService.GetUsersAsync(page, pageSize, keyword, role, isActive);
            return Ok(ApiResponse<object>.Ok(result));
        }

        [HttpGet("users/{id:guid}")]
        public async Task<IActionResult> GetUserById(Guid id)
        {
            var result = await _adminService.GetUserByIdAsync(id);
            return Ok(ApiResponse<object>.Ok(result));
        }

        [HttpPut("users/{id:guid}/lock")]
        public async Task<IActionResult> LockUser(Guid id)
        {
            await _adminService.LockUserAsync(id);
            return Ok(ApiResponse<object>.Ok(null, "User locked successfully."));
        }

        [HttpPut("users/{id:guid}/unlock")]
        public async Task<IActionResult> UnlockUser(Guid id)
        {
            await _adminService.UnlockUserAsync(id);
            return Ok(ApiResponse<object>.Ok(null, "User unlocked successfully."));
        }

        // ─── Companies ───────────────────────────────────────────────────────

        [HttpGet("companies")]
        public async Task<IActionResult> GetCompanies(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? keyword = null,
            [FromQuery] bool? isVerified = null,
            [FromQuery] bool? isDisabled = null)
        {
            var result = await _adminService.GetCompaniesAsync(page, pageSize, keyword, isVerified, isDisabled);
            return Ok(ApiResponse<object>.Ok(result));
        }

        [HttpPut("companies/{id:guid}/verify")]
        public async Task<IActionResult> VerifyCompany(Guid id)
        {
            await _adminService.VerifyCompanyAsync(id);
            return Ok(ApiResponse<object>.Ok(null, "Company verified."));
        }

        [HttpPut("companies/{id:guid}/disable")]
        public async Task<IActionResult> DisableCompany(Guid id)
        {
            await _adminService.DisableCompanyAsync(id);
            return Ok(ApiResponse<object>.Ok(null, "Company disabled."));
        }

        [HttpPut("companies/{id:guid}/enable")]
        public async Task<IActionResult> EnableCompany(Guid id)
        {
            await _adminService.EnableCompanyAsync(id);
            return Ok(ApiResponse<object>.Ok(null, "Company enabled."));
        }

        // ─── Jobs ─────────────────────────────────────────────────────────────

        [HttpGet("jobs")]
        public async Task<IActionResult> GetJobs(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? keyword = null,
            [FromQuery] bool? isHidden = null)
        {
            var result = await _adminService.GetJobsAsync(page, pageSize, keyword, isHidden);
            return Ok(ApiResponse<object>.Ok(result));
        }

        [HttpPut("jobs/{id:guid}/hide")]
        public async Task<IActionResult> HideJob(Guid id)
        {
            await _adminService.HideJobAsync(id);
            return Ok(ApiResponse<object>.Ok(null, "Job hidden."));
        }

        [HttpPut("jobs/{id:guid}/unhide")]
        public async Task<IActionResult> UnhideJob(Guid id)
        {
            await _adminService.UnhideJobAsync(id);
            return Ok(ApiResponse<object>.Ok(null, "Job unhidden."));
        }

        // ─── Audit Logs ───────────────────────────────────────────────────────

        [HttpGet("audit-logs")]
        public async Task<IActionResult> GetAuditLogs(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            [FromQuery] Guid? userId = null,
            [FromQuery] string? action = null,
            [FromQuery] DateTime? fromDate = null,
            [FromQuery] DateTime? toDate = null)
        {
            var result = await _auditLogService.GetPagedAsync(page, pageSize, userId, action, fromDate, toDate);
            return Ok(ApiResponse<object>.Ok(result));
        }
    }
}
