using JobRecruitment.API.DTOs.Company;

namespace JobRecruitment.API.DTOs.Job
{
    public class JobDetailResponse : JobResponse
    {
        public string? Description { get; set; }
        public string? Requirement { get; set; }
        public string? Benefit { get; set; }
        public int? Quantity { get; set; }
        public CompanyResponse Company { get; set; } = null!;
    }
}
