using JobApplicationTracker.Api.Models.DTOs.Company;
using JobApplicationTracker.Api.Models.Entities;

namespace JobApplicationTracker.Api.Extensions.Mapping;

public static class CompanyMappingExtensions
{
    public static CompanyDto ToDto(this Company company)
    {
        return new CompanyDto(
            company.Id,
            company.Name,
            company.WebSite,
            company.Industry,
            company.Location);
    }

    public static CompanySearchDto ToSearchDto(this Company company)
    {
        return new CompanySearchDto(
            company.Id,
            company.Name);
    }

    public static Company ToModel(this CreateCompanyDto createDto)
    {
        return new Company
        {
            Name = createDto.Name,
            WebSite = createDto.WebSite,
            Industry = createDto.Industry,
            Location = createDto.Location
        };
    }

    public static void UpdateModel(this UpdateCompanyDto updateDto, Company company)
    {
        company.Name = updateDto.Name;
        company.WebSite = updateDto.WebSite;
        company.Industry = updateDto.Industry;
        company.Location = updateDto.Location;
    }
}
