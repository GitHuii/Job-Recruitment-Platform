using System.ComponentModel.DataAnnotations;

namespace JobRecruitment.API.DTOs.Application
{
    public class UpdateApplicationStatusRequest
    {
        [Required]
        public string Status { get; set; } = string.Empty;
    }
}
