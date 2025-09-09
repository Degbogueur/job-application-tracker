using JobApplicationTracker.Api.Models.Enums;

namespace JobApplicationTracker.Api.Models.Entities;

public class JobOffer
{
    public int Id { get; init; }
    public string? ReqId { get; set; }
    public required string Title { get; set; }
    public string? Description { get; set; }
    public required string Url { get; set; }
    public required string NormalizedUrl { get; set; }
    public JobSource Source { get; set; }
    public DateTime? DatePosted { get; set; }
    public DateTime? ApplicationDeadline { get; set; }
    public string? Location { get; set; }
    public decimal? SalaryMin { get; set; }
    public decimal? SalaryMax { get; set; }

    public int CompanyId { get; set; }
    public Company? Company { get; set; }
    public ICollection<JobApplication> Applications { get; set; } = [];
}
