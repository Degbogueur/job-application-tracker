namespace JobApplicationTracker.Api.Models.DTOs.Company;

public record CreateCompanyDto(
    string Name,
    string? WebSite,
    string? Industry,
    string? Location
);
