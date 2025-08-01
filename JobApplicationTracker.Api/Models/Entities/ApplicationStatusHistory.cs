using JobApplicationTracker.Api.Models.Enums;

namespace JobApplicationTracker.Api.Models.Entities;

public class ApplicationStatusHistory
{
    public int Id { get; init; }
    public int JobApplicationId { get; set; }
    public JobApplication? JobApplication { get; set; }
    public ApplicationStatus Status { get; set; }
    public DateTime StatusDate { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}