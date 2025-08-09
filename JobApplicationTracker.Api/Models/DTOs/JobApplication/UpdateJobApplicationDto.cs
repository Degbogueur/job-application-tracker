using JobApplicationTracker.Api.Models.Enums;

namespace JobApplicationTracker.Api.Models.DTOs.JobApplication;

public record UpdateJobApplicationDto(
    DateTime ApplicationDate,
    ApplicationStatus CurrentStatus,
    decimal? ExpectedSalaryMin,
    decimal? ExpectedSalaryMax,
    int InterestRate,
    string? Notes,
    int JobOfferId
);