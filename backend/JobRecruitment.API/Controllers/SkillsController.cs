using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using JobRecruitment.API.Constants;
using JobRecruitment.API.DTOs;
using JobRecruitment.API.DTOs.Skill;
using JobRecruitment.API.Services.Interfaces;

namespace JobRecruitment.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SkillsController : ControllerBase
    {
        private readonly ISkillService _skillService;

        public SkillsController(ISkillService skillService)
        {
            _skillService = skillService;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAll([FromQuery] string? keyword)
        {
            var skills = await _skillService.GetAllAsync(keyword);
            return Ok(new ApiResponse<List<SkillResponse>> { Success = true, Message = "Skills retrieved successfully.", Data = skills });
        }

        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetById(int id)
        {
            var skill = await _skillService.GetByIdAsync(id);
            return Ok(new ApiResponse<SkillResponse> { Success = true, Message = "Skill retrieved successfully.", Data = skill });
        }

        [HttpPost]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> Create([FromBody] CreateSkillRequest request)
        {
            var skill = await _skillService.CreateAsync(request);
            return StatusCode(201, new ApiResponse<SkillResponse> { Success = true, Message = "Skill created successfully.", Data = skill });
        }

        [HttpPut("{id}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateSkillRequest request)
        {
            var skill = await _skillService.UpdateAsync(id, request);
            return Ok(new ApiResponse<SkillResponse> { Success = true, Message = "Skill updated successfully.", Data = skill });
        }

        [HttpDelete("{id}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> Delete(int id)
        {
            await _skillService.DeleteAsync(id);
            return Ok(new ApiResponse<string> { Success = true, Message = "Skill deleted successfully.", Data = null });
        }
    }
}
