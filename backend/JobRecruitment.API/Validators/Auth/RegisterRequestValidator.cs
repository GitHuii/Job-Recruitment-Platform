using FluentValidation;
using JobRecruitment.API.DTOs.Auth;
using System.Text.RegularExpressions;

namespace JobRecruitment.API.Validators.Auth
{
    public class RegisterRequestValidator : AbstractValidator<RegisterRequest>
    {
        public RegisterRequestValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required.")
                .EmailAddress().WithMessage("Email is not valid.");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("Password is required.")
                .MinimumLength(8).WithMessage("Password must be at least 8 characters long.")
                .Must(p => Regex.IsMatch(p, @"[A-Z]")).WithMessage("Password must contain at least one uppercase letter.")
                .Must(p => Regex.IsMatch(p, @"[a-z]")).WithMessage("Password must contain at least one lowercase letter.")
                .Must(p => Regex.IsMatch(p, @"[0-9]")).WithMessage("Password must contain at least one digit.");

            RuleFor(x => x.ConfirmPassword)
                .NotEmpty().WithMessage("Confirm password is required.")
                .Equal(x => x.Password).WithMessage("Passwords do not match.");

            RuleFor(x => x.FullName)
                .NotEmpty().WithMessage("Full name is required.")
                .MaximumLength(255).WithMessage("Full name must not exceed 255 characters.");

            RuleFor(x => x.Role)
                .NotEmpty().WithMessage("Role is required.")
                .Must(role => role == "Candidate" || role == "Employer")
                .WithMessage("Role must be either 'Candidate' or 'Employer'.");
        }
    }
}
