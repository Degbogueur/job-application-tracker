using FluentValidation;
using JobApplicationTracker.Api.Models.DTOs.JobApplication;

namespace JobApplicationTracker.Api.Validators.JobApplication;

public class UpdateApplicationStatusDtoValidator : AbstractValidator<UpdateApplicationStatusDto>
{
    public UpdateApplicationStatusDtoValidator()
    {
        RuleFor(x => x.Status)
            .IsInEnum().WithMessage("Invalid application status value");

        RuleFor(x => x.Date)
            .NotEmpty().WithMessage("The status change date is required")
            .LessThanOrEqualTo(DateTime.Today).WithMessage("The status change date cannot be in the future");

        RuleFor(x => x.RejectionReason)
            .IsInEnum().WithMessage("Invalid rejection reason value")
            .When(x => x.RejectionReason.HasValue);
    }
}
