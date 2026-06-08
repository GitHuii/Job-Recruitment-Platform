using System;
using System.Collections.Generic;

namespace JobRecruitment.API.Entities
{
    public class Company : BaseEntity
    {
        public Guid OwnerId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? LogoUrl { get; set; }
        public string? Website { get; set; }
        public string? Address { get; set; }
        public string? Description { get; set; }
        public int? EmployeeCount { get; set; }
        public bool IsVerified { get; set; } = false;
        public bool IsDisabled { get; set; } = false;

        public User Owner { get; set; } = null!;
        public ICollection<Job> Jobs { get; set; } = new List<Job>();
    }
}
