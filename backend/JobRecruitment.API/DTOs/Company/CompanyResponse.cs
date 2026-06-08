using System;

namespace JobRecruitment.API.DTOs.Company
{
    public class CompanyResponse
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? LogoUrl { get; set; }
        public string? Website { get; set; }
        public string? Address { get; set; }
        public string? Description { get; set; }
        public int? EmployeeCount { get; set; }
        public bool IsVerified { get; set; }
        public bool IsDisabled { get; set; }
        public string OwnerName { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}
