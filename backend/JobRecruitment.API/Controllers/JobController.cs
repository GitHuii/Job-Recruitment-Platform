using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using JobRecruitment.API.DTOs;
using JobRecruitment.API.DTOs.Job;
using JobRecruitment.API.Services.Interfaces;

namespace JobRecruitment.API.Controllers
{
    [ApiController]
    [Route("api/jobs")]
    public class JobController : ControllerBase
    {
        private readonly IJobService _jobService;

        public JobController(IJobService jobService)
        {
            _jobService = jobService;
        }

        [HttpPost]
        [Authorize(Roles = "Employer")]
        public async Task<IActionResult> Create([FromBody] CreateJobRequest request)
        {
            var job = await _jobService.CreateAsync(request);
            return StatusCode(201, new ApiResponse<JobResponse> { Success = true, Message = "Job created successfully.", Data = job });
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Employer")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateJobRequest request)
        {
            var job = await _jobService.UpdateAsync(id, request);
            return Ok(new ApiResponse<JobResponse> { Success = true, Message = "Job updated successfully.", Data = job });
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Employer")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _jobService.DeleteAsync(id);
            return Ok(new ApiResponse<string> { Success = true, Message = "Job deleted successfully." });
        }

        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetById(Guid id)
        {
            var job = await _jobService.GetByIdAsync(id);
            return Ok(new ApiResponse<JobDetailResponse> { Success = true, Message = "Job retrieved.", Data = job });
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> Search([FromQuery] JobSearchRequest request)
        {
            var result = await _jobService.SearchAsync(request);
            return Ok(new ApiResponse<PaginationResponse<JobResponse>> { Success = true, Message = "Jobs retrieved.", Data = result });
        }

        [HttpGet("my")]
        [Authorize(Roles = "Employer")]
        public async Task<IActionResult> GetMyJobs()
        {
            var jobs = await _jobService.GetMyJobsAsync();
            return Ok(new ApiResponse<List<JobResponse>> { Success = true, Message = "Jobs retrieved.", Data = jobs });
        }

        [HttpPut("{id}/publish")]
        [Authorize(Roles = "Employer")]
        public async Task<IActionResult> Publish(Guid id)
        {
            await _jobService.PublishAsync(id);
            return Ok(new ApiResponse<string> { Success = true, Message = "Job published successfully." });
        }

        [HttpPut("{id}/close")]
        [Authorize(Roles = "Employer")]
        public async Task<IActionResult> Close(Guid id)
        {
            await _jobService.CloseAsync(id);
            return Ok(new ApiResponse<string> { Success = true, Message = "Job closed successfully." });
        }
    }
}
