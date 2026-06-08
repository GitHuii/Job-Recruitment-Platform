using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using JobRecruitment.API.DTOs;
using JobRecruitment.API.DTOs.Company;

namespace JobRecruitment.API.Services.Interfaces
{
    public interface ICompanyService
    {
        Task<CompanyResponse> CreateAsync(CreateCompanyRequest request);
        Task<CompanyResponse> UpdateAsync(Guid id, UpdateCompanyRequest request);
        Task DeleteAsync(Guid id);
        Task<string> UploadLogoAsync(Guid id, IFormFile file);
        Task<CompanyDetailResponse> GetByIdAsync(Guid id);
        Task<List<CompanyResponse>> GetMyCompaniesAsync();
        Task<PaginationResponse<CompanyResponse>> GetPagedAsync(int page, int pageSize, string? keyword);
    }
}
