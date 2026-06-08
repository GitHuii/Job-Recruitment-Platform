using System;
using System.Collections.Generic;

namespace JobRecruitment.API.DTOs.Job
{
    public class CreateJobRequest
    {
        public Guid CompanyId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? Requirement { get; set; }
        public string? Benefit { get; set; }
        public decimal? SalaryMin { get; set; }
        public decimal? SalaryMax { get; set; }
        public string? Location { get; set; }
        public int ExperienceYear { get; set; }
        public int? Quantity { get; set; }
        public DateTime ExpiredDate { get; set; }
        public List<int>? SkillIds { get; set; }
    }
}
