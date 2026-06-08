using System;
using System.Collections.Generic;

namespace JobRecruitment.API.Entities
{
    public class CV
    {
        public Guid Id { get; set; }
        public Guid CandidateProfileId { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string FileUrl { get; set; } = string.Empty;
        public long FileSize { get; set; }
        public bool IsDefault { get; set; }
        public DateTime CreatedAt { get; set; }

        public CandidateProfile CandidateProfile { get; set; } = null!;
        // public ICollection<Application> Applications { get; set; } = new List<Application>();
    }
}
