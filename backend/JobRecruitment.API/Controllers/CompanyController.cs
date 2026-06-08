using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using JobRecruitment.API.DTOs;
using JobRecruitment.API.DTOs.Company;
using JobRecruitment.API.Services.Interfaces;

namespace JobRecruitment.API.Controllers
{
    [ApiController]
    [Route("api/companies")]
    public class CompanyController : ControllerBase
    {
        private readonly ICompanyService _companyService;

        public CompanyController(ICompanyService companyService)
        {
            _companyService = companyService;
        }

        [HttpPost]
        [Authorize(Roles = "Employer")]
        public async Task<IActionResult> Create([FromBody] CreateCompanyRequest request)
        {
            var company = await _companyService.CreateAsync(request);
            return StatusCode(201, new ApiResponse<CompanyResponse> { Success = true, Message = "Company created successfully.", Data = company });
        }

        [HttpGet("mine")]
        [Authorize(Roles = "Employer")]
        public async Task<IActionResult> GetMine()
        {
            var companies = await _companyService.GetMyCompaniesAsync();
            return Ok(new ApiResponse<List<CompanyResponse>> { Success = true, Message = "Your companies retrieved successfully.", Data = companies });
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetPaged([FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] string? keyword = null)
        {
            var pagination = await _companyService.GetPagedAsync(page, pageSize, keyword);
            return Ok(new ApiResponse<PaginationResponse<CompanyResponse>> { Success = true, Message = "Companies retrieved successfully.", Data = pagination });
        }

        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetById(Guid id)
        {
            var company = await _companyService.GetByIdAsync(id);
            return Ok(new ApiResponse<CompanyDetailResponse> { Success = true, Message = "Company detail retrieved successfully.", Data = company });
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Employer")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateCompanyRequest request)
        {
            var company = await _companyService.UpdateAsync(id, request);
            return Ok(new ApiResponse<CompanyResponse> { Success = true, Message = "Company updated successfully.", Data = company });
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Employer")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _companyService.DeleteAsync(id);
            return Ok(new ApiResponse<string> { Success = true, Message = "Company deleted successfully.", Data = null });
        }

        [HttpPost("{id}/logo")]
        [Authorize(Roles = "Employer")]
        public async Task<IActionResult> UploadLogo(Guid id, IFormFile file)
        {
            var logoUrl = await _companyService.UploadLogoAsync(id, file);
            return Ok(new ApiResponse<string> { Success = true, Message = "Logo uploaded successfully.", Data = logoUrl });
        }
    }
}
