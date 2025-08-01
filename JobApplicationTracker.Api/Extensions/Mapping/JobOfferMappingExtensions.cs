using JobApplicationTracker.Api.Models.DTOs.JobOffer;
using JobApplicationTracker.Api.Models.Entities;

namespace JobApplicationTracker.Api.Extensions.Mapping;

public static class JobOfferMappingExtensions
{
    public static JobOfferDto ToDto(this JobOffer jobOffer)
    {
        return new JobOfferDto(
            jobOffer.Id,
            jobOffer.Title,
            jobOffer.Description,
            jobOffer.Url,
            jobOffer.Source,
            jobOffer.DatePosted,
            jobOffer.ApplicationDeadline,
            jobOffer.Location,
            jobOffer.SalaryMin,
            jobOffer.SalaryMax,
            jobOffer.Company != null ? jobOffer.Company.ToDto() : null
        );
    }

    public static JobOffer ToModel(this CreateJobOfferDto createDto)
    {
        return new JobOffer
        {
            Title = createDto.Title,
            Description = createDto.Description,
            Url = createDto.Url,
            NormalizedUrl = UrlExtensions.NormalizeUrl(createDto.Url),
            Source = createDto.Source,
            DatePosted = createDto.DatePosted,
            ApplicationDeadline = createDto.ApplicationDeadline,
            Location = createDto.Location,
            SalaryMin = createDto.SalaryMin,
            SalaryMax = createDto.SalaryMax,
            CompanyId = createDto.CompanyId
        };
    }

    public static void UpdateModel(this UpdateJobOfferDto updateDto, JobOffer jobOffer)
    {
        jobOffer.Title = updateDto.Title;
        jobOffer.Description = updateDto.Description;
        jobOffer.Url = updateDto.Url;
        jobOffer.NormalizedUrl = UrlExtensions.NormalizeUrl(updateDto.Url);
        jobOffer.Source = updateDto.Source;
        jobOffer.DatePosted = updateDto.DatePosted;
        jobOffer.ApplicationDeadline = updateDto.ApplicationDeadline;
        jobOffer.Location = updateDto.Location;
        jobOffer.SalaryMin = updateDto.SalaryMin;
        jobOffer.SalaryMax = updateDto.SalaryMax;
        jobOffer.CompanyId = updateDto.CompanyId;
    }

    public static JobOfferSearchDto ToSearchDto(this JobOffer jobOffer)
    {
        return new JobOfferSearchDto(
            jobOffer.Title,
            jobOffer.Url,
            jobOffer.Company != null ? jobOffer.Company.ToDto() : null
        );
    }
}
