using System;
using System.Collections.Generic;

namespace JobRecruitment.API.Entities
{
    public class CandidateProfile : BaseEntity
    {
        public Guid UserId { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? Address { get; set; }
        public string? Education { get; set; }
        public string? Experience { get; set; }
        public int ExperienceYear { get; set; }
        public decimal? ExpectedSalary { get; set; }
        public string? Summary { get; set; }

        public User User { get; set; } = null!;
        public ICollection<CandidateSkill> CandidateSkills { get; set; } = new List<CandidateSkill>();
        public ICollection<CV> CVs { get; set; } = new List<CV>();
    }
}
