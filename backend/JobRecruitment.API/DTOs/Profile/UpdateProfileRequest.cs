namespace JobRecruitment.API.DTOs.Profile
{
    public class UpdateProfileRequest
    {
        public string FullName { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public string? Summary { get; set; }
        public string? Education { get; set; }
        public string? Experience { get; set; }
        public int ExperienceYear { get; set; }
        public decimal? ExpectedSalary { get; set; }
        public string? Address { get; set; }
    }
}
