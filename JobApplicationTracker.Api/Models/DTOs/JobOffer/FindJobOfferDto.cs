namespace JobApplicationTracker.Api.Models.DTOs.JobOffer;

public record FindJobOfferDto(
    string Url,
    string? Title,
    int? CompanyId
);
