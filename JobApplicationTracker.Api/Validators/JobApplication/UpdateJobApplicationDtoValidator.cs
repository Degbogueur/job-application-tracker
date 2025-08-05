using FluentValidation;
using JobApplicationTracker.Api.Models.DTOs.JobApplication;

namespace JobApplicationTracker.Api.Validators.JobApplication;

public class UpdateJobApplicationDtoValidator : BaseValidator<UpdateJobApplicationDto>
{
    public UpdateJobApplicationDtoValidator()
    {
        RuleFor(x => x.ApplicationDate)
            .NotEmpty().WithMessage("The application date is required")
            .LessThanOrEqualTo(DateTime.Today).WithMessage("The application date cannot be in the future");

        RuleFor(x => x.CurrentStatus)
            .IsInEnum().WithMessage("Invalid application status value");

        RuleFor(x => x.ExpectedSalaryMin)
            .GreaterThan(0).WithMessage("The minimum expected salary must be greater than 0")
            .When(x => x.ExpectedSalaryMin.HasValue);

        RuleFor(x => x.ExpectedSalaryMax)
            .GreaterThan(0).WithMessage("The maximum expected salary must be greater than 0")
            .When(x => x.ExpectedSalaryMax.HasValue);

        RuleFor(x => x.ExpectedSalaryMax)
            .GreaterThanOrEqualTo(x => x.ExpectedSalaryMin)
            .WithMessage("The maximum expected salary must be greater or equal to the minimum expected salary")
            .When(x => x.ExpectedSalaryMax.HasValue && x.ExpectedSalaryMin.HasValue);

        RuleFor(x => x.InterestRate)
            .InclusiveBetween(1, 5).WithMessage("The interest rate must be between 1 and 5 inclusive");

        RuleFor(x => x.Resume)
            .Must(HaveAllowedExtension).WithMessage("Only PDF and Word files are allowed")
            .When(x => x.Resume != null && x.Resume.Length > 0)
            .Must(file => NotExceedMaxSize(file)).WithMessage("File size cannot exceed 5MB")
            .When(x => x.Resume != null && x.Resume.Length > 0);

        RuleFor(x => x.CoverLetter)
            .Must(HaveAllowedExtension).WithMessage("Only PDF and Word files are allowed")
            .When(x => x.CoverLetter != null && x.CoverLetter.Length > 0)
            .Must(file => NotExceedMaxSize(file)).WithMessage("File size cannot exceed 5MB")
            .When(x => x.CoverLetter != null && x.CoverLetter.Length > 0);

        RuleFor(x => x.JobOfferId)
            .NotEmpty().WithMessage("The related job offer is required");
    }
}
