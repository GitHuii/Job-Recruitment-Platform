using FluentValidation;
using JobRecruitment.API.DTOs.Profile;

namespace JobRecruitment.API.Validators.Profile
{
    public class UpdateProfileRequestValidator : AbstractValidator<UpdateProfileRequest>
    {
        public UpdateProfileRequestValidator()
        {
            RuleFor(x => x.FullName)
                .NotEmpty().WithMessage("Full Name is required.")
                .MaximumLength(255).WithMessage("Full Name cannot exceed 255 characters.");

            RuleFor(x => x.PhoneNumber)
                .MaximumLength(20).WithMessage("Phone Number cannot exceed 20 characters.")
                .When(x => !string.IsNullOrEmpty(x.PhoneNumber));

            RuleFor(x => x.ExperienceYear)
                .GreaterThanOrEqualTo(0).WithMessage("Experience Year must be greater than or equal to 0.");

            RuleFor(x => x.ExpectedSalary)
                .GreaterThanOrEqualTo(0).WithMessage("Expected Salary must be greater than or equal to 0.")
                .When(x => x.ExpectedSalary.HasValue);

            RuleFor(x => x.Address)
                .MaximumLength(500).WithMessage("Address cannot exceed 500 characters.")
                .When(x => !string.IsNullOrEmpty(x.Address));
        }
    }
}
