using AutoMapper;
using JobRecruitment.API.DTOs.Auth;
using JobRecruitment.API.DTOs.Profile;
using JobRecruitment.API.DTOs.Skill;
using JobRecruitment.API.DTOs.Company;
using JobRecruitment.API.DTOs.Job;
using JobRecruitment.API.DTOs.Application;
using JobRecruitment.API.DTOs.Notification;
using JobRecruitment.API.DTOs.AuditLog;
using JobRecruitment.API.Entities;
using System.Linq;

namespace JobRecruitment.API.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<User, UserResponse>()
                .ForMember(dest => dest.RoleName, opt => opt.MapFrom(src => src.Role.Name));

            CreateMap<CandidateProfile, ProfileResponse>()
                .ForMember(dest => dest.FullName,   opt => opt.MapFrom(src => src.User.FullName))
                .ForMember(dest => dest.Email,      opt => opt.MapFrom(src => src.User.Email))
                .ForMember(dest => dest.PhoneNumber,opt => opt.MapFrom(src => src.User.PhoneNumber))
                .ForMember(dest => dest.AvatarUrl,  opt => opt.MapFrom(src => src.User.AvatarUrl))
                .ForMember(dest => dest.Skills,     opt => opt.MapFrom(src => src.CandidateSkills.Select(cs => cs.Skill)))
                .ForMember(dest => dest.Cvs,        opt => opt.MapFrom(src => src.CVs));

            CreateMap<CV, CvResponse>();
            CreateMap<Skill, SkillResponse>();

            CreateMap<Company, CompanyResponse>()
                .ForMember(dest => dest.OwnerName, opt => opt.MapFrom(src => src.Owner.FullName));

            CreateMap<Company, CompanyDetailResponse>()
                .ForMember(dest => dest.OwnerName, opt => opt.MapFrom(src => src.Owner.FullName))
                .ForMember(dest => dest.TotalJobs, opt => opt.Ignore());

            CreateMap<Job, JobResponse>()
                .ForMember(dest => dest.CompanyName,      opt => opt.MapFrom(src => src.Company.Name))
                .ForMember(dest => dest.CompanyLogoUrl,   opt => opt.MapFrom(src => src.Company.LogoUrl))
                .ForMember(dest => dest.IsCompanyVerified,opt => opt.MapFrom(src => src.Company.IsVerified))
                .ForMember(dest => dest.Skills,           opt => opt.MapFrom(src => src.JobSkills.Select(js => js.Skill)));

            CreateMap<Job, JobDetailResponse>()
                .IncludeBase<Job, JobResponse>()
                .ForMember(dest => dest.Company, opt => opt.MapFrom(src => src.Company));

            CreateMap<Application, ApplicationResponse>()
                .ForMember(dest => dest.JobTitle,       opt => opt.MapFrom(src => src.Job.Title))
                .ForMember(dest => dest.CompanyName,    opt => opt.MapFrom(src => src.Job.Company.Name))
                .ForMember(dest => dest.CompanyLogoUrl, opt => opt.MapFrom(src => src.Job.Company.LogoUrl))
                .ForMember(dest => dest.CVFileName,     opt => opt.MapFrom(src => src.CV.FileName))
                .ForMember(dest => dest.Status,         opt => opt.MapFrom(src => src.Status.ToString()));

            CreateMap<Application, ApplicantResponse>()
                .ForMember(dest => dest.CandidateFullName,  opt => opt.MapFrom(src => src.Candidate.FullName))
                .ForMember(dest => dest.CandidateEmail,     opt => opt.MapFrom(src => src.Candidate.Email))
                .ForMember(dest => dest.CandidateAvatarUrl, opt => opt.MapFrom(src => src.Candidate.AvatarUrl))
                .ForMember(dest => dest.CVFileName,         opt => opt.MapFrom(src => src.CV.FileName))
                .ForMember(dest => dest.CVFileUrl,          opt => opt.MapFrom(src => src.CV.FileUrl))
                .ForMember(dest => dest.Status,             opt => opt.MapFrom(src => src.Status.ToString()));

            CreateMap<Notification, NotificationResponse>();

            CreateMap<AuditLog, AuditLogResponse>()
                .ForMember(dest => dest.UserEmail, opt => opt.MapFrom(src => src.User.Email));
        }
    }
}
