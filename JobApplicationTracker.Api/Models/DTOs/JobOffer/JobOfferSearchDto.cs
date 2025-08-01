using JobApplicationTracker.Api.Models.DTOs.Company;

namespace JobApplicationTracker.Api.Models.DTOs.JobOffer;

public record JobOfferSearchDto(
    string Title,
    string Url,
    CompanyDto? Company
);