using FluentValidation;
using JobRecruitment.API.DTOs.Application;
using System.Linq;

namespace JobRecruitment.API.Validators.Application
{
    public class UpdateApplicationStatusRequestValidator : AbstractValidator<UpdateApplicationStatusRequest>
    {
        private readonly string[] _validStatuses = new[] { "Reviewing", "Interview", "Accepted", "Rejected" };

        public UpdateApplicationStatusRequestValidator()
        {
            RuleFor(x => x.Status)
                .NotEmpty().WithMessage("Status is required.")
                .Must(status => _validStatuses.Contains(status))
                .WithMessage($"Status must be one of: {string.Join(", ", _validStatuses)}.");
        }
    }
}
