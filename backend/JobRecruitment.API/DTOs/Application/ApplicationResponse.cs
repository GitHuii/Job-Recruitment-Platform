using System;

namespace JobRecruitment.API.DTOs.Application
{
    public class ApplicationResponse
    {
        public Guid Id { get; set; }
        public Guid JobId { get; set; }
        public string JobTitle { get; set; } = string.Empty;
        public string CompanyName { get; set; } = string.Empty;
        public string? CompanyLogoUrl { get; set; }
        public Guid CVId { get; set; }
        public string CVFileName { get; set; } = string.Empty;
        public string? CoverLetter { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime AppliedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
