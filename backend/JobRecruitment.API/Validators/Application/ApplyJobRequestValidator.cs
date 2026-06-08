using FluentValidation;
using JobRecruitment.API.DTOs.Application;

namespace JobRecruitment.API.Validators.Application
{
    public class ApplyJobRequestValidator : AbstractValidator<ApplyJobRequest>
    {
        public ApplyJobRequestValidator()
        {
            RuleFor(x => x.JobId)
                .NotEmpty().WithMessage("JobId is required.");

            RuleFor(x => x.CVId)
                .NotEmpty().WithMessage("CVId is required.");
        }
    }
}
