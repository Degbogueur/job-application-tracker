namespace JobApplicationTracker.Api.Models.DTOs.Company;

public record CompanyDto(
    int Id,
    string Name,
    string? WebSite,
    string? Industry,
    string? Location
);
