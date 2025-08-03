using JobApplicationTracker.Api.Models.Enums;

namespace JobApplicationTracker.Api.Models.DTOs.JobApplication;

public record UpdateApplicationStatusDto(
    ApplicationStatus Status,
    DateTime Date,
    string? Notes,
    RejectionReason? RejectionReason = null,
    string? RejectionDetails = null
);
