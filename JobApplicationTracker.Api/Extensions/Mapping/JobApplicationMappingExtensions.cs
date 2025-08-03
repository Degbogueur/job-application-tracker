using JobApplicationTracker.Api.Models.DTOs.JobApplication;
using JobApplicationTracker.Api.Models.Entities;

namespace JobApplicationTracker.Api.Extensions.Mapping;

public static class JobApplicationMappingExtensions
{
    public static JobApplicationDto ToDto(this JobApplication jobApplication)
    {
        return new JobApplicationDto(
            jobApplication.Id,
            jobApplication.ApplicationDate,
            jobApplication.CurrentStatus,
            jobApplication.ExpectedSalaryMin,
            jobApplication.ExpectedSalaryMax,
            jobApplication.InterestRate,
            jobApplication.ResumeFilePath,
            jobApplication.CoverLetterFilePath,
            jobApplication.Notes,
            jobApplication.RejectionReason,
            jobApplication.RejectionDetails,
            jobApplication.JobOffer != null ? jobApplication.JobOffer.ToDto() : null
        );
    }

    public static JobApplication ToModel(this CreateJobApplicationDto createDto)
    {
        return new JobApplication
        {
            ApplicationDate = createDto.ApplicationDate,
            CurrentStatus = createDto.CurrentStatus,
            ExpectedSalaryMin = createDto.ExpectedSalaryMin,
            ExpectedSalaryMax = createDto.ExpectedSalaryMax,
            InterestRate = createDto.InterestRate,
            ResumeFilePath = createDto.ResumeFilePath,
            CoverLetterFilePath = createDto.CoverLetterFilePath,
            Notes = createDto.Notes,
            JobOfferId = createDto.JobOfferId
        };
    }

    public static void UpdateModel(this UpdateJobApplicationDto updateDto, JobApplication jobApplication)
    {
        jobApplication.ApplicationDate = updateDto.ApplicationDate;
        jobApplication.CurrentStatus = updateDto.CurrentStatus;
        jobApplication.ExpectedSalaryMin = updateDto.ExpectedSalaryMin;
        jobApplication.ExpectedSalaryMax = updateDto.ExpectedSalaryMax;
        jobApplication.InterestRate = updateDto.InterestRate;
        jobApplication.ResumeFilePath = updateDto.ResumeFilePath;
        jobApplication.CoverLetterFilePath = updateDto.CoverLetterFilePath;
        jobApplication.Notes = updateDto.Notes;
        jobApplication.JobOfferId = updateDto.JobOfferId;
    }

    public static ApplicationStatusHistory ToModel(this UpdateApplicationStatusDto updateDto, int applicationId)
    {
        return new ApplicationStatusHistory
        {
            JobApplicationId = applicationId,
            Status = updateDto.Status,
            StatusDate = updateDto.Date,
            Notes = updateDto.Notes
        };
    }
}
