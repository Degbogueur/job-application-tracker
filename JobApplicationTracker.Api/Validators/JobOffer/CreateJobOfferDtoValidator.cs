using FluentValidation;
using JobApplicationTracker.Api.Models.DTOs.JobOffer;

namespace JobApplicationTracker.Api.Validators.JobOffer;

public class CreateJobOfferDtoValidator : BaseValidator<CreateJobOfferDto>
{
    public CreateJobOfferDtoValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Job title is required")
            .Length(2, 100).WithMessage("Job title must be between 2 and 100 characters");

        RuleFor(x => x.Url)
            .NotEmpty().WithMessage("Job posting URL is required")
            .Must(BeAValidUrl).WithMessage("Invalid URL format")
            .MaximumLength(500).WithMessage("Job posting URL cannot exceed 500 characters");

        RuleFor(x => x.Source)
            .IsInEnum().WithMessage("Invalid job source value");

        RuleFor(x => x.DatePosted)
            .LessThanOrEqualTo(DateTime.Today)
            .WithMessage("The posting date cannot be in the future")
            .When(x => x.DatePosted.HasValue);

        RuleFor(x => x.ApplicationDeadline)
            .GreaterThanOrEqualTo(x => x.DatePosted)
            .WithMessage("The application deadline cannot be earlier than the posting date")
            .When(x => x.ApplicationDeadline.HasValue && x.DatePosted.HasValue);

        RuleFor(x => x.ApplicationDeadline)
            .GreaterThanOrEqualTo(DateTime.Today)
            .WithMessage("The application deadline cannot be in the past")
            .When(x => x.ApplicationDeadline.HasValue);

        RuleFor(x => x.SalaryMin)
            .GreaterThan(0).WithMessage("The minimum salary must be greater than 0")
            .When(x => x.SalaryMin.HasValue);

        RuleFor(x => x.SalaryMax)
            .GreaterThan(0).WithMessage("The maximum salary must be greater than 0")
            .When(x => x.SalaryMax.HasValue);

        RuleFor(x => x.SalaryMax)
            .GreaterThanOrEqualTo(x => x.SalaryMin)
            .WithMessage("The maximum salary must be greater or equal to the minimum salary")
            .When(x => x.SalaryMax.HasValue && x.SalaryMin.HasValue);

        RuleFor(x => x.CompanyId)
            .NotEmpty().WithMessage("The related company is required");
    }
}
public class FindJobOfferDtoValidator : BaseValidator<FindJobOfferDto>
{
    public FindJobOfferDtoValidator()
    {
        RuleFor(x => x.Url)
            .NotEmpty().WithMessage("Job posting URL is required")
            .Must(BeAValidUrl).WithMessage("Invalid URL format")
            .MaximumLength(500).WithMessage("Job posting URL cannot exceed 500 characters");
        
        RuleFor(x => x.Title)
            .Length(3, 100).WithMessage("Job title must be between 2 and 100 characters")
            .When(x => !string.IsNullOrEmpty(x.Title));

        RuleFor(x => x.CompanyId)
            .NotEqual(0).WithMessage("Invalid related company")
            .When(x => x.CompanyId.HasValue);
    }
}
