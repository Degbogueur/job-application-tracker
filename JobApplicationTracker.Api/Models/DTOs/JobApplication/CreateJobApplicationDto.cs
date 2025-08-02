using JobApplicationTracker.Api.Models.Enums;

namespace JobApplicationTracker.Api.Models.DTOs.JobApplication;

public record CreateJobApplicationDto(
    DateTime ApplicationDate,
    ApplicationStatus CurrentStatus,
    decimal? ExpectedSalaryMin,
    decimal? ExpectedSalaryMax,
    int InterestRate,
    string? ResumeFilePath,
    string? CoverLetterFilePath,
    string? Notes,
    int JobOfferId
);
