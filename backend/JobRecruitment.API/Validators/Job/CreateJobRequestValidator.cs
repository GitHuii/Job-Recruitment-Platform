using FluentValidation;
using JobRecruitment.API.DTOs.Job;
using System;

namespace JobRecruitment.API.Validators.Job
{
    public class CreateJobRequestValidator : AbstractValidator<CreateJobRequest>
    {
        public CreateJobRequestValidator()
        {
            RuleFor(x => x.CompanyId)
                .NotEmpty().WithMessage("CompanyId is required.");

            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Title is required.")
                .MaximumLength(255).WithMessage("Title must not exceed 255 characters.");

            RuleFor(x => x.ExperienceYear)
                .GreaterThanOrEqualTo(0).WithMessage("ExperienceYear must be >= 0.");

            RuleFor(x => x.Quantity)
                .GreaterThan(0).When(x => x.Quantity.HasValue)
                .WithMessage("Quantity must be greater than 0.");

            RuleFor(x => x.ExpiredDate)
                .GreaterThan(DateTime.UtcNow.Date)
                .WithMessage("ExpiredDate must be a future date.");

            RuleFor(x => x.SalaryMin)
                .GreaterThanOrEqualTo(0).When(x => x.SalaryMin.HasValue)
                .WithMessage("SalaryMin must be >= 0.");

            RuleFor(x => x.SalaryMax)
                .GreaterThanOrEqualTo(x => x.SalaryMin ?? 0)
                .When(x => x.SalaryMax.HasValue && x.SalaryMin.HasValue)
                .WithMessage("SalaryMax must be >= SalaryMin.");
        }
    }
}
