using System;

namespace JobRecruitment.API.Entities
{
    public class JobSkill
    {
        public Guid JobId { get; set; }
        public int SkillId { get; set; }

        public Job Job { get; set; } = null!;
        public Skill Skill { get; set; } = null!;
    }
}
