using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using JobRecruitment.API.DTOs;
using JobRecruitment.API.DTOs.Application;
using JobRecruitment.API.Services.Interfaces;

namespace JobRecruitment.API.Controllers
{
    [ApiController]
    [Route("api/applications")]
    public class ApplicationController : ControllerBase
    {
        private readonly IApplicationService _applicationService;

        public ApplicationController(IApplicationService applicationService)
        {
            _applicationService = applicationService;
        }

        [HttpPost]
        [Authorize(Roles = "Candidate")]
        public async Task<IActionResult> Apply([FromBody] ApplyJobRequest request)
        {
            var result = await _applicationService.ApplyAsync(request);
            return StatusCode(201, new ApiResponse<ApplicationResponse> { Success = true, Message = "Ứng tuyển thành công.", Data = result });
        }

        [HttpGet("my")]
        [Authorize(Roles = "Candidate")]
        public async Task<IActionResult> GetMyApplications([FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] string? status = null)
        {
            var result = await _applicationService.GetMyApplicationsAsync(page, pageSize, status);
            return Ok(new ApiResponse<PaginationResponse<ApplicationResponse>> { Success = true, Message = "Danh sách hồ sơ ứng tuyển của bạn.", Data = result });
        }

        [HttpGet("job/{jobId}")]
        [Authorize(Roles = "Employer")]
        public async Task<IActionResult> GetApplicantsByJob(Guid jobId, [FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] string? status = null)
        {
            var result = await _applicationService.GetApplicantsByJobAsync(jobId, page, pageSize, status);
            return Ok(new ApiResponse<PaginationResponse<ApplicantResponse>> { Success = true, Message = "Danh sách ứng viên cho công việc.", Data = result });
        }

        [HttpPut("{id}/status")]
        [Authorize(Roles = "Employer")]
        public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] UpdateApplicationStatusRequest request)
        {
            var result = await _applicationService.UpdateStatusAsync(id, request);
            return Ok(new ApiResponse<ApplicationResponse> { Success = true, Message = "Cập nhật trạng thái ứng tuyển thành công.", Data = result });
        }
    }
}
