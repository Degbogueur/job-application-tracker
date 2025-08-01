using JobApplicationTracker.Api.Models.DTOs.Company;
using JobApplicationTracker.Api.Models.Enums;

namespace JobApplicationTracker.Api.Models.DTOs.JobOffer;

public record JobOfferDto(
    int Id,
    string Title,
    string? Description,
    string Url,
    JobSource Source,
    DateTime? DatePosted,
    DateTime? ApplicationDeadline,
    string? Location,
    decimal? SalaryMin,
    decimal? SalaryMax,
    CompanyDto? Company
);
