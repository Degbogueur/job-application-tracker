using Hangfire;
using JobApplicationTracker.Api.Data;
using JobApplicationTracker.Api.Exceptions;
using JobApplicationTracker.Api.Extensions;
using JobApplicationTracker.Api.Extensions.Mapping;
using JobApplicationTracker.Api.Models.DTOs.Company;
using JobApplicationTracker.Api.Models.DTOs.JobApplication;
using JobApplicationTracker.Api.Models.DTOs.JobOffer;
using JobApplicationTracker.Api.Models.Entities;
using JobApplicationTracker.Api.Models.Enums;
using JobApplicationTracker.Api.Models.Results;
using JobApplicationTracker.Api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace JobApplicationTracker.Api.Services;

public class JobApplicationService : IJobApplicationService
{
    private readonly JobTrackerDbContext _dbContext;
    private readonly ICompanyService _companyService;
    private readonly IJobOfferService _jobOfferService;

    public JobApplicationService(JobTrackerDbContext dbContext, ICompanyService companyService, IJobOfferService jobOfferService)
    {
        _dbContext = dbContext;
        _companyService = companyService;
        _jobOfferService = jobOfferService;
    }

    public async Task<PagedResult<JobApplicationDto>> GetAllAsync(
        PaginationParameters parameters, CancellationToken cancellation = default)
    {
        return await _dbContext.JobApplications
            .Include(a => a.JobOffer)
                .ThenInclude(o => o!.Company)
            .Select(a => a.ToDto())
            .AsNoTracking()
            .ToPagedResultAsync(parameters.Page, parameters.PageSize, cancellation);
    }

    public async Task<PagedResult<JobApplicationDto>> GetAllByUserIdAsync(
        string userId, PaginationParameters parameters, CancellationToken cancellation = default)
    {
        return await _dbContext.JobApplications
            .Where(a => a.UserId == userId)
            .Include(a => a.JobOffer)
                .ThenInclude(o => o!.Company)
            .Select(a => a.ToDto())
            .AsNoTracking()
            .ToPagedResultAsync(parameters.Page, parameters.PageSize, cancellation);
    }

    public async Task<JobApplicationDto?> GetByIdAsync(int id, CancellationToken cancellation = default)
    {
        return await _dbContext.JobApplications
            .Include(a => a.JobOffer)
                .ThenInclude(o => o!.Company)
            .Select(a => a.ToDto())
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.Id == id, cancellation);
    }

    public async Task<JobApplicationDto> AddAsync(CreateJobApplicationDto createDto, CancellationToken cancellation = default)
    {
        var jobApplication = createDto.ToModel();

        await _dbContext.JobApplications.AddAsync(jobApplication, cancellation);
        await _dbContext.SaveChangesAsync(cancellation);

        var detailedApplication = await _dbContext.JobApplications
            .Include(a => a.JobOffer)
                .ThenInclude(o => o!.Company)
            .FirstAsync(a => a.Id == jobApplication.Id, cancellation);

        var companyName = detailedApplication.JobOffer!.Company!.Name;
        var jobTitle = detailedApplication.JobOffer.Title;
        var applicationDate = detailedApplication.ApplicationDate;

        BackgroundJob.Enqueue<IFileStorageBackgroundService>
            (s => s.UploadApplicationFilesAsync(
                jobApplication.Id,
                companyName, 
                jobTitle,
                applicationDate,
                createDto.Resume,
                createDto.CoverLetter,
                cancellation));

        return detailedApplication.ToDto();
    }

    public async Task UpdateAsync(int id, UpdateJobApplicationDto updateDto, CancellationToken cancellation = default)
    {
        var jobApplication = await _dbContext.JobApplications.FirstOrDefaultAsync(a => a.Id == id, cancellation);
        if (jobApplication == null)
            throw new NotFoundException("Job application", id);

        // TODO: Add backgroud service for file upload

        updateDto.UpdateModel(jobApplication);
        await _dbContext.SaveChangesAsync(cancellation);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellation = default)
    {
        var deletedApplication = await _dbContext.JobApplications
            .Where(a => a.Id == id)
            .ExecuteDeleteAsync(cancellation);

        return deletedApplication > 0;
    }    

    public async Task<JobApplicationDto> SubmitApplicationWorkflowAsync(ApplicationWorkflowDto workflowDto, CancellationToken cancellation = default)
    {
        using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellation);
        try
        {
            var company = await GetOrCreateCompany(workflowDto.Company, cancellation);

            var jobOffer = await GetOrCreateJobOffer(workflowDto.JobOffer with { CompanyId = company.Id }, cancellation);

            var application = await AddAsync(workflowDto.Application with { JobOfferId = jobOffer.Id }, cancellation);

            await AddInitialStatusHistoryAsync(application.Id, application.CurrentStatus, application.ApplicationDate, cancellation);

            await _dbContext.SaveChangesAsync(cancellation);

            await transaction.CommitAsync(cancellation);
            return application;
        }
        catch
        {
            await transaction.RollbackAsync(cancellation);
            throw;
        }
    }

    public async Task UpdateStatusAsync(int id, UpdateApplicationStatusDto updateStatusDto, CancellationToken cancellation = default)
    {
        var applicationStatus = updateStatusDto.ToModel(id);
        await _dbContext.ApplicationStatusHistories.AddAsync(applicationStatus, cancellation);

        var application = await _dbContext.JobApplications.FirstOrDefaultAsync(a => a.Id == id, cancellation);
        if (application != null)
        {
            application.CurrentStatus = updateStatusDto.Status;

            if (updateStatusDto.Status == ApplicationStatus.Rejected)
            {
                application.RejectionReason = updateStatusDto.RejectionReason;
                application.RejectionDetails = updateStatusDto.RejectionDetails;
            }
        }

        await _dbContext.SaveChangesAsync(cancellation);
    }

    public async Task UpdateFilesPathsAsync(int id, string? resumePath, string? coverLetterPath, CancellationToken cancellation)
    {
        await _dbContext.JobApplications
            .Where(a => a.Id == id)
            .ExecuteUpdateAsync(a => a
                .SetProperty(a => a.ResumeFilePath, a => resumePath ?? a.ResumeFilePath)
                .SetProperty(a => a.CoverLetterFilePath, a => coverLetterPath ?? a.CoverLetterFilePath),
                cancellation);
    }

    private async Task<CompanyDto> GetOrCreateCompany(CreateCompanyDto dto , CancellationToken cancellation = default)
    {
        var company = await _companyService.GetByNameAsync(dto.Name, cancellation);
        if (company == null)
            company = await _companyService.AddAsync(dto, cancellation);

        return company;
    }

    private async Task<JobOfferDto> GetOrCreateJobOffer(CreateJobOfferDto dto, CancellationToken cancellation = default)
    {
        var jobOffer = await _jobOfferService.FindExistingJobOfferAsync(dto.Url, dto.Title, dto.CompanyId, cancellation);
        if (jobOffer == null)
            jobOffer = await _jobOfferService.AddAsync(dto, cancellation);

        return jobOffer;
    }

    private async Task AddInitialStatusHistoryAsync(int applicationId, ApplicationStatus status, DateTime date, CancellationToken cancellation = default)
    {
        var statusHistory = new ApplicationStatusHistory
        {
            JobApplicationId = applicationId,
            Status = status,
            StatusDate = date
        };
        await _dbContext.ApplicationStatusHistories.AddAsync(statusHistory, cancellation);
    }
}
