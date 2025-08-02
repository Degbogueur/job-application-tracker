using JobApplicationTracker.Api.Models.DTOs.JobOffer;
using JobApplicationTracker.Api.Models.Enums;

namespace JobApplicationTracker.Api.Models.DTOs.JobApplication;

public record JobApplicationDto(
    int Id,
    DateTime ApplicationDate,
    ApplicationStatus CurrentStatus,
    decimal? ExpectedSalaryMin,
    decimal? ExpectedSalaryMax,
    int InterestRate,
    string? ResumeFilePath,
    string? CoverLetterFilePath,
    string? Notes,
    RejectionReason? RejectionReason,
    string? RejectionDetails,
    JobOfferDto? JobOffer
);
