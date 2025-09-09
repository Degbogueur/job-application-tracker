namespace JobApplicationTracker.Api.Models.DTOs.JobOffer;

public class FindJobOfferDto
{
    public string? ReqId { get; set; }
    public int? CompanyId { get; set; }
    public string? Title { get; set; }
    public string? Location { get; set; }
    public DateTime? DatePosted { get; set; }
    public string? Url { get; set; }

    public bool HasReqId() 
        => !string.IsNullOrWhiteSpace(ReqId) && CompanyId.HasValue;

    public bool HasComposite()
        => CompanyId.HasValue && !string.IsNullOrWhiteSpace(Title);

    public bool HasUrl()
        => !string.IsNullOrWhiteSpace(Url);
}
