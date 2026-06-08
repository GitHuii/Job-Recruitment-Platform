using System;
using JobRecruitment.API.Enums;

namespace JobRecruitment.API.Entities
{
    public class Application
    {
        public Guid Id { get; set; }
        public Guid JobId { get; set; }
        public Guid CandidateId { get; set; }
        public Guid CVId { get; set; }
        public string? CoverLetter { get; set; }
        public ApplicationStatus Status { get; set; } = ApplicationStatus.Pending;
        public DateTime AppliedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public Job Job { get; set; } = null!;
        public User Candidate { get; set; } = null!;
        public CV CV { get; set; } = null!;
    }

    public class FavoriteJob
    {
        public Guid CandidateId { get; set; }
        public Guid JobId { get; set; }
        public DateTime CreatedAt { get; set; }

        public User Candidate { get; set; } = null!;
        public Job Job { get; set; } = null!;
    }
}
