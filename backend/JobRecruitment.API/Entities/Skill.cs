using System.Collections.Generic;

namespace JobRecruitment.API.Entities
{
    public class Skill
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        public ICollection<CandidateSkill> CandidateSkills { get; set; } = new List<CandidateSkill>();
        // public ICollection<JobSkill> JobSkills { get; set; } = new List<JobSkill>();
    }
}
