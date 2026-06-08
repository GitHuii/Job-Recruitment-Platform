using System.ComponentModel.DataAnnotations;

namespace JobRecruitment.API.DTOs.Company
{
    public class UpdateCompanyRequest
    {
        [Required]
        [MaxLength(255)]
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        [MaxLength(255)]
        public string? Website { get; set; }

        [MaxLength(500)]
        public string? Address { get; set; }

        public int? EmployeeCount { get; set; }
    }
}
