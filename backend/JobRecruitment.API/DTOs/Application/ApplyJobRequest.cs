using System;

namespace JobRecruitment.API.DTOs.Application
{
    public class ApplyJobRequest
    {
        public Guid JobId { get; set; }
        public Guid CVId { get; set; }
        public string? CoverLetter { get; set; }
    }
}
