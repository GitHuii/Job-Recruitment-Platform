using System;
using System.Collections.Generic;
using JobRecruitment.API.Enums;

namespace JobRecruitment.API.Entities
{
    public class Job : BaseEntity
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
        public int ViewCount { get; set; } = 0;
        public JobStatus Status { get; set; } = JobStatus.Draft;
        public bool IsHidden { get; set; } = false;

        public Company Company { get; set; } = null!;
        public ICollection<JobSkill> JobSkills { get; set; } = new List<JobSkill>();
        public ICollection<Application> Applications { get; set; } = new List<Application>();
        public ICollection<FavoriteJob> FavoriteJobs { get; set; } = new List<FavoriteJob>();
    }
}
