using JobApplicationTracker.Api.Models.Enums;

namespace JobApplicationTracker.Api.Models.Entities;

public class JobApplication
{
    public int Id { get; init; }
    //public string UserId { get; set; }
    public DateTime ApplicationDate { get; set; }
    public ApplicationStatus CurrentStatus { get; set; }
    public decimal? ExpectedSalaryMin { get; set; }
    public decimal? ExpectedSalaryMax { get; set; }
    public int InterestRate { get; set; }
    public string? ResumeFilePath { get; set; }
    public string? CoverLetterFilePath { get; set; }
    public string? Notes { get; set; }
    public RejectionReason? RejectionReason { get; set; }
    public string? RejectionDetails { get; set; }

    public int JobOfferId { get; set; }
    public JobOffer? JobOffer { get; set; }
    public ICollection<ApplicationStatusHistory> StatusHistory { get; set; } = [];
}
