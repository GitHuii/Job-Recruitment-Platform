using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using JobRecruitment.API.DTOs.Profile;

namespace JobRecruitment.API.Services.Interfaces
{
    public interface IProfileService
    {
        Task<ProfileResponse> GetProfileAsync();
        Task<ProfileResponse> UpdateProfileAsync(UpdateProfileRequest request);
        Task<string> UploadAvatarAsync(IFormFile file);
        Task<CvResponse> UploadCvAsync(IFormFile file);
        Task<List<CvResponse>> GetCvsAsync();
        Task SetDefaultCvAsync(Guid cvId);
        Task DeleteCvAsync(Guid cvId);
        Task<(byte[] FileBytes, string FileName, string MimeType)> GetCvFileAsync(Guid cvId);
        Task AddSkillAsync(int skillId);
        Task RemoveSkillAsync(int skillId);
    }
}
