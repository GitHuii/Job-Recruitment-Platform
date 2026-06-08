using FluentValidation;
using JobRecruitment.API.DTOs.Company;

namespace JobRecruitment.API.Validators.Company
{
    public class UpdateCompanyRequestValidator : AbstractValidator<UpdateCompanyRequest>
    {
        public UpdateCompanyRequestValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name is required.")
                .MaximumLength(255).WithMessage("Name must not exceed 255 characters.");

            RuleFor(x => x.Website)
                .MaximumLength(255).WithMessage("Website must not exceed 255 characters.")
                .Must(x => string.IsNullOrEmpty(x) || x.StartsWith("http://") || x.StartsWith("https://"))
                .WithMessage("Website must start with http:// or https://.");

            RuleFor(x => x.Address)
                .MaximumLength(500).WithMessage("Address must not exceed 500 characters.");

            RuleFor(x => x.EmployeeCount)
                .GreaterThan(0).When(x => x.EmployeeCount.HasValue).WithMessage("Employee count must be greater than 0.");
        }
    }
}
