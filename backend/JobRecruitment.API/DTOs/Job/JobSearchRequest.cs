namespace JobRecruitment.API.DTOs.Job
{
    public class JobSearchRequest
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
        public string? Keyword { get; set; }
        public string? Location { get; set; }
        public int? SkillId { get; set; }
        public decimal? SalaryMin { get; set; }
        public decimal? SalaryMax { get; set; }
        public int? ExperienceYear { get; set; }
        public string? Sort { get; set; } // "newest" | "salary_desc" | "salary_asc" | "most_viewed"
    }
}
