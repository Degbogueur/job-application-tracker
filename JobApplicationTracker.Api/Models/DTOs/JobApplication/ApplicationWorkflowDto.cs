using JobApplicationTracker.Api.Models.DTOs.Company;
using JobApplicationTracker.Api.Models.DTOs.JobOffer;

namespace JobApplicationTracker.Api.Models.DTOs.JobApplication;

public record ApplicationWorkflowDto(
    CreateCompanyDto Company,
    CreateJobOfferDto JobOffer,
    CreateJobApplicationDto Application
);
