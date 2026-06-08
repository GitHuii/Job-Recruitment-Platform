using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using JobRecruitment.API.DTOs;
using JobRecruitment.API.DTOs.Job;
using JobRecruitment.API.Services.Interfaces;

namespace JobRecruitment.API.Controllers
{
    [ApiController]
    [Route("api/favorites")]
    public class FavoriteController : ControllerBase
    {
        private readonly IFavoriteService _favoriteService;

        public FavoriteController(IFavoriteService favoriteService)
        {
            _favoriteService = favoriteService;
        }

        [HttpPost("{jobId}")]
        [Authorize(Roles = "Candidate")]
        public async Task<IActionResult> Add(Guid jobId)
        {
            await _favoriteService.AddAsync(jobId);
            return Ok(new ApiResponse<string> { Success = true, Message = "Lưu việc làm thành công." });
        }

        [HttpDelete("{jobId}")]
        [Authorize(Roles = "Candidate")]
        public async Task<IActionResult> Remove(Guid jobId)
        {
            await _favoriteService.RemoveAsync(jobId);
            return Ok(new ApiResponse<string> { Success = true, Message = "Bỏ lưu việc làm thành công." });
        }

        [HttpGet]
        [Authorize(Roles = "Candidate")]
        public async Task<IActionResult> GetMyFavorites([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            var result = await _favoriteService.GetMyFavoritesAsync(page, pageSize);
            return Ok(new ApiResponse<PaginationResponse<JobResponse>> { Success = true, Message = "Danh sách việc làm đã lưu.", Data = result });
        }
    }
}
