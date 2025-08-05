using FluentValidation;
using JobApplicationTracker.Api.Models.DTOs.JobOffer;

namespace JobApplicationTracker.Api.Validators.JobOffer;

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
