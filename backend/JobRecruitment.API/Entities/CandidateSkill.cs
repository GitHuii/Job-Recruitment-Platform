using System;

namespace JobRecruitment.API.Entities
{
    public class CandidateSkill
    {
        public Guid CandidateProfileId { get; set; }
        public int SkillId { get; set; }

        public CandidateProfile CandidateProfile { get; set; } = null!;
        public Skill Skill { get; set; } = null!;
    }
}
