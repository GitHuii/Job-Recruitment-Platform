using FluentValidation;
using JobRecruitment.API.DTOs.Skill;

namespace JobRecruitment.API.Validators.Skill
{
    public class CreateSkillRequestValidator : AbstractValidator<CreateSkillRequest>
    {
        public CreateSkillRequestValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Skill name is required.")
                .MaximumLength(100).WithMessage("Skill name cannot exceed 100 characters.");
        }
    }
}
