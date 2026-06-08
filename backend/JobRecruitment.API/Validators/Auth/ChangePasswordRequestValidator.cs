using FluentValidation;
using JobRecruitment.API.DTOs.Auth;
using System.Text.RegularExpressions;

namespace JobRecruitment.API.Validators.Auth
{
    public class ChangePasswordRequestValidator : AbstractValidator<ChangePasswordRequest>
    {
        public ChangePasswordRequestValidator()
        {
            RuleFor(x => x.CurrentPassword)
                .NotEmpty().WithMessage("Current password is required.");

            RuleFor(x => x.NewPassword)
                .NotEmpty().WithMessage("New password is required.")
                .MinimumLength(8).WithMessage("New password must be at least 8 characters long.")
                .Must(p => Regex.IsMatch(p, @"[A-Z]")).WithMessage("New password must contain at least one uppercase letter.")
                .Must(p => Regex.IsMatch(p, @"[a-z]")).WithMessage("New password must contain at least one lowercase letter.")
                .Must(p => Regex.IsMatch(p, @"[0-9]")).WithMessage("New password must contain at least one digit.");

            RuleFor(x => x.ConfirmNewPassword)
                .NotEmpty().WithMessage("Confirm new password is required.")
                .Equal(x => x.NewPassword).WithMessage("Passwords do not match.");
        }
    }
}
