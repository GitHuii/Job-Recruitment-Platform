using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using JobRecruitment.API.Constants;
using JobRecruitment.API.DTOs;
using JobRecruitment.API.DTOs.Company;
using JobRecruitment.API.Entities;
using JobRecruitment.API.Exceptions;
using JobRecruitment.API.Helpers;
using JobRecruitment.API.Repositories.Interfaces;
using JobRecruitment.API.Services.Interfaces;

namespace JobRecruitment.API.Services.Implementations
{
    public class CompanyService : ICompanyService
    {
        private readonly ICompanyRepository _companyRepo;
        private readonly ICurrentUserService _currentUser;
        private readonly IMapper _mapper;
        private readonly IWebHostEnvironment _env;

        public CompanyService(
            ICompanyRepository companyRepo,
            ICurrentUserService currentUser,
            IMapper mapper,
            IWebHostEnvironment env)
        {
            _companyRepo = companyRepo;
            _currentUser = currentUser;
            _mapper = mapper;
            _env = env;
        }

        public async Task<CompanyResponse> CreateAsync(CreateCompanyRequest request)
        {
            var userId = _currentUser.UserId;
            if (_currentUser.Role != "Employer")
            {
                throw new ForbiddenException("Only Employers can create companies.");
            }

            var company = new Company
            {
                Id = Guid.NewGuid(),
                OwnerId = userId,
                Name = request.Name,
                Description = request.Description,
                Website = request.Website,
                Address = request.Address,
                EmployeeCount = request.EmployeeCount,
                IsVerified = false,
                IsDisabled = false,
                CreatedAt = DateTime.UtcNow
            };

            await _companyRepo.AddAsync(company);

            // Re-fetch to include owner navigation property for mapper
            var createdCompany = await _companyRepo.GetByIdWithOwnerAsync(company.Id);
            return _mapper.Map<CompanyResponse>(createdCompany);
        }

        public async Task<CompanyResponse> UpdateAsync(Guid id, UpdateCompanyRequest request)
        {
            var userId = _currentUser.UserId;
            var company = await _companyRepo.GetByIdWithOwnerAsync(id);
            if (company == null)
            {
                throw new NotFoundException("Company not found.");
            }

            if (company.OwnerId != userId)
            {
                throw new ForbiddenException("You don't have permission to update this company.");
            }

            company.Name = request.Name;
            company.Description = request.Description;
            company.Website = request.Website;
            company.Address = request.Address;
            company.EmployeeCount = request.EmployeeCount;
            company.UpdatedAt = DateTime.UtcNow;

            await _companyRepo.UpdateAsync(company);

            return _mapper.Map<CompanyResponse>(company);
        }

        public async Task DeleteAsync(Guid id)
        {
            var userId = _currentUser.UserId;
            var company = await _companyRepo.GetByIdAsync(id);
            if (company == null)
            {
                throw new NotFoundException("Company not found.");
            }

            if (company.OwnerId != userId)
            {
                throw new ForbiddenException("You don't have permission to delete this company.");
            }

            var hasPublishedJobs = await _companyRepo.HasPublishedJobsAsync(id);
            if (hasPublishedJobs)
            {
                throw new BusinessException("Không thể xóa công ty còn tin tuyển dụng đang mở");
            }

            company.IsDeleted = true;
            company.DeletedAt = DateTime.UtcNow;

            await _companyRepo.UpdateAsync(company);
        }

        public async Task<string> UploadLogoAsync(Guid id, IFormFile file)
        {
            var userId = _currentUser.UserId;
            var company = await _companyRepo.GetByIdAsync(id);
            if (company == null)
            {
                throw new NotFoundException("Company not found.");
            }

            if (company.OwnerId != userId)
            {
                throw new ForbiddenException("You don't have permission to modify this company's logo.");
            }

            if (file == null || file.Length == 0)
            {
                throw new BusinessException("File is empty.");
            }

            if (file.Length > FileSettings.MaxLogoSize)
            {
                throw new BusinessException("File size exceeds 5MB limit.");
            }

            if (!FileHelper.IsValidImage(file))
            {
                throw new BusinessException("Invalid image file format. Only JPEG/PNG allowed.");
            }

            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (string.IsNullOrEmpty(ext)) ext = ".jpg"; // fallback

            var fileName = $"{Guid.NewGuid()}{ext}";
            var uploadDir = Path.Combine(_env.WebRootPath, FileSettings.LogoFolder);
            Directory.CreateDirectory(uploadDir);
            var filePath = Path.Combine(uploadDir, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            // Remove old logo if exists
            if (!string.IsNullOrEmpty(company.LogoUrl))
            {
                var oldFileName = Path.GetFileName(company.LogoUrl);
                var oldFilePath = Path.Combine(uploadDir, oldFileName);
                if (File.Exists(oldFilePath))
                {
                    try
                    {
                        File.Delete(oldFilePath);
                    }
                    catch
                    {
                        // Ignore delete errors
                    }
                }
            }

            company.LogoUrl = $"/{FileSettings.LogoFolder}/{fileName}";
            company.UpdatedAt = DateTime.UtcNow;
            await _companyRepo.UpdateAsync(company);

            return company.LogoUrl;
        }

        public async Task<CompanyDetailResponse> GetByIdAsync(Guid id)
        {
            var company = await _companyRepo.GetByIdWithOwnerAsync(id);
            if (company == null)
            {
                throw new NotFoundException("Company not found.");
            }

            var response = _mapper.Map<CompanyDetailResponse>(company);
            response.TotalJobs = await _companyRepo.GetPublishedJobsCountAsync(id);
            return response;
        }

        public async Task<List<CompanyResponse>> GetMyCompaniesAsync()
        {
            var userId = _currentUser.UserId;
            if (_currentUser.Role != "Employer")
            {
                throw new ForbiddenException("Only Employers can view their companies.");
            }

            var companies = await _companyRepo.GetByOwnerIdAsync(userId);
            return _mapper.Map<List<CompanyResponse>>(companies);
        }

        public async Task<PaginationResponse<CompanyResponse>> GetPagedAsync(int page, int pageSize, string? keyword)
        {
            var (items, total) = await _companyRepo.GetPagedAsync(page, pageSize, keyword);
            var mappedItems = _mapper.Map<List<CompanyResponse>>(items);

            return new PaginationResponse<CompanyResponse>
            {
                Items = mappedItems,
                Page = page,
                PageSize = pageSize,
                TotalItems = total,
                TotalPages = (int)Math.Ceiling((double)total / pageSize)
            };
        }
    }
}
