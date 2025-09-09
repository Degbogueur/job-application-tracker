using JobApplicationTracker.Api.Models.Enums;

namespace JobApplicationTracker.Api.Models.DTOs.JobOffer;

public record CreateJobOfferDto(
    string? ReqId,
    string Title,
    string? Description,
    string Url,
    JobSource Source,
    DateTime? DatePosted,
    DateTime? ApplicationDeadline,
    string? Location,
    decimal? SalaryMin,
    decimal? SalaryMax,
    int CompanyId
);
