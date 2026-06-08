using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using JobRecruitment.API.DTOs;
using JobRecruitment.API.DTOs.Profile;
using JobRecruitment.API.Services.Interfaces;

namespace JobRecruitment.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ProfileController : ControllerBase
    {
        private readonly IProfileService _profileService;

        public ProfileController(IProfileService profileService)
        {
            _profileService = profileService;
        }

        [HttpGet]
        public async Task<IActionResult> GetProfile()
        {
            var profile = await _profileService.GetProfileAsync();
            return Ok(new ApiResponse<ProfileResponse> { Success = true, Message = "Profile retrieved successfully.", Data = profile });
        }

        [HttpPut]
        public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileRequest request)
        {
            var profile = await _profileService.UpdateProfileAsync(request);
            return Ok(new ApiResponse<ProfileResponse> { Success = true, Message = "Profile updated successfully.", Data = profile });
        }

        [HttpPost("avatar")]
        public async Task<IActionResult> UploadAvatar(IFormFile file)
        {
            var url = await _profileService.UploadAvatarAsync(file);
            return Ok(new ApiResponse<string> { Success = true, Message = "Avatar uploaded successfully.", Data = url });
        }

        [HttpPost("cv")]
        public async Task<IActionResult> UploadCv(IFormFile file)
        {
            var cv = await _profileService.UploadCvAsync(file);
            return Ok(new ApiResponse<CvResponse> { Success = true, Message = "CV uploaded successfully.", Data = cv });
        }

        [HttpGet("cvs")]
        public async Task<IActionResult> GetCvs()
        {
            var cvs = await _profileService.GetCvsAsync();
            return Ok(new ApiResponse<List<CvResponse>> { Success = true, Message = "CVs retrieved successfully.", Data = cvs });
        }

        [HttpPut("cv/{id}/set-default")]
        public async Task<IActionResult> SetDefaultCv(Guid id)
        {
            await _profileService.SetDefaultCvAsync(id);
            return Ok(new ApiResponse<string> { Success = true, Message = "CV set as default successfully.", Data = null });
        }

        [HttpDelete("cv/{id}")]
        public async Task<IActionResult> DeleteCv(Guid id)
        {
            await _profileService.DeleteCvAsync(id);
            return Ok(new ApiResponse<string> { Success = true, Message = "CV deleted successfully.", Data = null });
        }

        [HttpGet("cv/{id}/view")]
        public async Task<IActionResult> ViewCv(Guid id)
        {
            var (fileBytes, fileName, mimeType) = await _profileService.GetCvFileAsync(id);
            return File(fileBytes, mimeType, fileName);
        }

        [HttpPost("skills")]
        public async Task<IActionResult> AddSkill([FromBody] AddSkillRequest request)
        {
            await _profileService.AddSkillAsync(request.SkillId);
            return Ok(new ApiResponse<string> { Success = true, Message = "Skill added successfully.", Data = null });
        }

        [HttpDelete("skills/{skillId}")]
        public async Task<IActionResult> RemoveSkill(int skillId)
        {
            await _profileService.RemoveSkillAsync(skillId);
            return Ok(new ApiResponse<string> { Success = true, Message = "Skill removed successfully.", Data = null });
        }
    }
}
