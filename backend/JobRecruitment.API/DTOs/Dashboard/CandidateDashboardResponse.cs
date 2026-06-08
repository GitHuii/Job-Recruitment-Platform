namespace JobRecruitment.API.DTOs.Dashboard
{
    public class CandidateDashboardResponse
    {
        public int TotalApplications { get; set; }
        public int PendingApplications { get; set; }
        public int ReviewingApplications { get; set; }
        public int InterviewApplications { get; set; }
        public int AcceptedApplications { get; set; }
        public int RejectedApplications { get; set; }
    }
}
