using System;
using System.Collections.Generic;
using JobRecruitment.API.DTOs.Skill;
using JobRecruitment.API.Enums;

namespace JobRecruitment.API.DTOs.Job
{
    public class JobResponse
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Location { get; set; }
        public decimal? SalaryMin { get; set; }
        public decimal? SalaryMax { get; set; }
        public int ExperienceYear { get; set; }
        public JobStatus Status { get; set; }
        public bool IsHidden { get; set; }
        public DateTime ExpiredDate { get; set; }
        public int ViewCount { get; set; }
        public DateTime CreatedAt { get; set; }
        public Guid CompanyId { get; set; }
        public string CompanyName { get; set; } = string.Empty;
        public string? CompanyLogoUrl { get; set; }
        public bool IsCompanyVerified { get; set; }
        public List<SkillResponse> Skills { get; set; } = new();
    }
}
