using System;

namespace JobRecruitment.API.DTOs.Company
{
    public class CompanyDetailResponse : CompanyResponse
    {
        public int TotalJobs { get; set; }
    }
}
