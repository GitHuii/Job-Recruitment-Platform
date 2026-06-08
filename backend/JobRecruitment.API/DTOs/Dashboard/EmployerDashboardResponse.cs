namespace JobRecruitment.API.DTOs.Dashboard
{
    public class EmployerDashboardResponse
    {
        public int TotalCompanies { get; set; }
        public int TotalJobs { get; set; }
        public int TotalApplications { get; set; }
        public int TotalCandidates { get; set; } // distinct candidates
    }
}
