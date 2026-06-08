using System;

namespace JobRecruitment.API.DTOs.Application
{
    public class ApplicantResponse
    {
        public Guid Id { get; set; }
        public Guid CandidateId { get; set; }
        public string CandidateFullName { get; set; } = string.Empty;
        public string CandidateEmail { get; set; } = string.Empty;
        public string? CandidateAvatarUrl { get; set; }
        public Guid CVId { get; set; }
        public string CVFileName { get; set; } = string.Empty;
        public string CVFileUrl { get; set; } = string.Empty;
        public string? CoverLetter { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime AppliedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
