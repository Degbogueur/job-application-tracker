using FluentValidation;
using JobApplicationTracker.Api.Models.DTOs.Company;
using JobApplicationTracker.Api.Models.DTOs.JobApplication;
using JobApplicationTracker.Api.Models.DTOs.JobOffer;

namespace JobApplicationTracker.Api.Validators.JobApplication;

public class ApplicationWorkflowDtoValidator : BaseValidator<ApplicationWorkflowDto>
{
    public ApplicationWorkflowDtoValidator(
        IValidator<CreateCompanyDto> companyValidator,
        IValidator<CreateJobOfferDto> jobOfferValidator,
        IValidator<CreateJobApplicationDto> applicationValidator)
    {
        RuleFor(x => x.Company)
            .NotNull()
            .SetValidator(companyValidator);

        RuleFor(x => x.JobOffer)
            .NotNull()
            .SetValidator(jobOfferValidator);

        RuleFor(x => x.Application)
            .NotNull()
            .SetValidator(applicationValidator);
    }
}
