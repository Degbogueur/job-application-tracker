namespace JobApplicationTracker.Api.Models.Entities;

public class Company
{
    public int Id { get; init; }
    public required string Name { get; set; }
    public string? WebSite { get; set; }
    public string? Industry { get; set; }
    public string? Location { get; set; }

    public ICollection<JobOffer> JobOffers { get; set; } = [];
}
