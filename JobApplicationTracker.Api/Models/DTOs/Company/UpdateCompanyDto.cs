namespace JobApplicationTracker.Api.Models.DTOs.Company;

public record UpdateCompanyDto(
    string Name,
    string? WebSite,
    string? Industry,
    string? Location
);
