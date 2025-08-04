using FluentValidation;
using JobApplicationTracker.Api.Models.DTOs.Company;

namespace JobApplicationTracker.Api.Validators.Company;

public class CreateCompanyDtoValidator : BaseValidator<CreateCompanyDto>
{
    public CreateCompanyDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Company name is required")
            .Length(2, 100).WithMessage("Company name must be between 2 and 100 characters");

        RuleFor(x => x.WebSite)
            .Must(BeAValidUrl).When(x => !string.IsNullOrEmpty(x.WebSite)).WithMessage("Invalid URL format")
            .MaximumLength(200).WithMessage("Company website cannot exceed 200 characters")
            .When(x => !string.IsNullOrEmpty(x.WebSite));

        RuleFor(x => x.Industry)
            .MaximumLength(100).WithMessage("Company industry cannot exceed 100 characters")
            .When(x => !string.IsNullOrEmpty(x.Industry));

        RuleFor(x => x.Location)
            .MaximumLength(100).WithMessage("Company location cannot exceed 100 characters")
            .When(x => !string.IsNullOrEmpty(x.Location));
    }
}
