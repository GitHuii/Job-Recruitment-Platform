using System;
using System.Collections.Generic;
using JobRecruitment.API.DTOs.Skill;

namespace JobRecruitment.API.DTOs.Profile
{
    public class ProfileResponse
    {
        public Guid UserId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public string? AvatarUrl { get; set; }
        public string? Summary { get; set; }
        public string? Education { get; set; }
        public string? Experience { get; set; }
        public int ExperienceYear { get; set; }
        public decimal? ExpectedSalary { get; set; }
        public string? Address { get; set; }

        public List<SkillResponse> Skills { get; set; } = new List<SkillResponse>();
        public List<CvResponse> Cvs { get; set; } = new List<CvResponse>();
    }
}
