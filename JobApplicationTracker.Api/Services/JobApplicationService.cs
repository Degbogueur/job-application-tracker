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
using Microsoft.Extensions.Caching.Memory;

namespace JobApplicationTracker.Api.Services;

public class JobApplicationService(
    JobTrackerDbContext dbContext, 
    ICompanyService companyService, 
    IJobOfferService jobOfferService,
    IMemoryCache memoryCache,
    IBackgroundJobClient backgroundJob) : IJobApplicationService
{
    private const int CACHE_MAX_PAGES = 1;
    private readonly HashSet<string> _cacheKeys = [];
    private readonly object _cacheKeysLock = new();

    public async Task<PagedResult<JobApplicationDto>> GetAllAsync(
        PaginationParameters parameters, CancellationToken cancellation = default)
    {
        return await dbContext.JobApplications
            .Include(a => a.JobOffer)
                .ThenInclude(o => o!.Company)
            .Select(a => a.ToDto())
            .AsNoTracking()
            .ToPagedResultAsync(parameters.Page, parameters.PageSize, cancellation);
    }

    public async Task<PagedResult<JobApplicationDto>> GetAllByUserIdAsync(
        string userId, PaginationParameters parameters, CancellationToken cancellation = default)
    {
        if (parameters.Page <= CACHE_MAX_PAGES)
        {
            var cacheKey = $"job_applications_user_{userId}_list_page_{parameters.Page}_size_{parameters.PageSize}";

            if (memoryCache.TryGetValue(cacheKey, out var cachedResult) &&
                cachedResult is PagedResult<JobApplicationDto> cachedApplications)
            {
                return cachedApplications;
            }

            var applications = await dbContext.JobApplications
                .Where(a => a.UserId == userId)
                .Include(a => a.JobOffer)
                    .ThenInclude(o => o!.Company)
                .Select(a => a.ToDto())
                .AsNoTracking()
                .ToPagedResultAsync(parameters.Page, parameters.PageSize, cancellation);

            StoreUserListInCache(cacheKey, applications);
            return applications;
        }

        return await dbContext.JobApplications
            .Where(a => a.UserId == userId)
            .Include(a => a.JobOffer)
                .ThenInclude(o => o!.Company)
            .Select(a => a.ToDto())
            .AsNoTracking()
            .ToPagedResultAsync(parameters.Page, parameters.PageSize, cancellation);
    }

    public async Task<JobApplicationDto?> GetByIdAsync(int id, CancellationToken cancellation = default)
    {
        var cacheKey = $"job_applications_item_id_{id}";

        if (!memoryCache.TryGetValue(cacheKey, out JobApplicationDto? jobApplication))
        {
            jobApplication = await dbContext.JobApplications
                .Where(a => a.Id == id)
                .Include(a => a.JobOffer)
                    .ThenInclude(o => o!.Company)
                .Select(a => a.ToDto())
                .AsNoTracking()
                .FirstOrDefaultAsync(cancellation);

            if (jobApplication != null)
            {
                StoreInCache(cacheKey, jobApplication, absoluteExpiration: 2, slidingExpiration: 1);
            }
        }

        return jobApplication;
    }

    public async Task<JobApplicationDto> AddAsync(CreateJobApplicationDto createDto, CancellationToken cancellation = default)
    {
        var jobApplication = createDto.ToModel();

        await dbContext.JobApplications.AddAsync(jobApplication, cancellation);
        await dbContext.SaveChangesAsync(cancellation);

        var detailedApplication = await dbContext.JobApplications
            .Include(a => a.JobOffer)
                .ThenInclude(o => o!.Company)
            .FirstAsync(a => a.Id == jobApplication.Id, cancellation);

        var companyName = detailedApplication.JobOffer!.Company!.Name;
        var jobTitle = detailedApplication.JobOffer.Title;
        var applicationDate = detailedApplication.ApplicationDate;

        backgroundJob.Enqueue<IFileStorageBackgroundService>
            (s => s.UploadApplicationFilesAsync(
                jobApplication.Id,
                companyName, 
                jobTitle,
                applicationDate,
                createDto.Resume,
                createDto.CoverLetter,
                cancellation));

        RemoveUserApplicationsListCache(jobApplication.UserId);

        return detailedApplication.ToDto();
    }

    public async Task UpdateAsync(int id, UpdateJobApplicationDto updateDto, CancellationToken cancellation = default)
    {
        var jobApplication = await dbContext.JobApplications.FirstOrDefaultAsync(a => a.Id == id, cancellation);
        if (jobApplication == null)
            throw new NotFoundException("Job application", id);

        // TODO: Add backgroud service for file upload

        updateDto.UpdateModel(jobApplication);
        await dbContext.SaveChangesAsync(cancellation);

        RemoveCachedApplicationById(id);
        RemoveUserApplicationsListCache(userId: jobApplication.UserId);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellation = default)
    {
        var deletedApplication = await dbContext.JobApplications
            .Where(a => a.Id == id)
            .ExecuteDeleteAsync(cancellation);

        var isDeleted = deletedApplication > 0;

        if (isDeleted)
        {
            RemoveCachedApplicationById(id);
            // TODO: Remove user cached applications
        }

        return isDeleted;
    }    

    public async Task<JobApplicationDto> SubmitApplicationWorkflowAsync(ApplicationWorkflowDto workflowDto, CancellationToken cancellation = default)
    {
        using var transaction = await dbContext.Database.BeginTransactionAsync(cancellation);
        try
        {
            var company = await GetOrCreateCompany(workflowDto.Company, cancellation);

            var jobOffer = await GetOrCreateJobOffer(workflowDto.JobOffer with { CompanyId = company.Id }, cancellation);

            var application = await AddAsync(workflowDto.Application with { JobOfferId = jobOffer.Id }, cancellation);

            await AddInitialStatusHistoryAsync(application.Id, application.CurrentStatus, application.ApplicationDate, cancellation);

            await dbContext.SaveChangesAsync(cancellation);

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
        var application = await dbContext.JobApplications.FirstOrDefaultAsync(a => a.Id == id, cancellation);
        if (application == null)
            return;

        var applicationStatus = updateStatusDto.ToModel(id);
        await dbContext.ApplicationStatusHistories.AddAsync(applicationStatus, cancellation);

        application.CurrentStatus = updateStatusDto.Status;

        if (updateStatusDto.Status == ApplicationStatus.Rejected)
        {
            application.RejectionReason = updateStatusDto.RejectionReason;
            application.RejectionDetails = updateStatusDto.RejectionDetails;
        }

        await dbContext.SaveChangesAsync(cancellation);

        RemoveCachedApplicationById(id);
        RemoveUserApplicationsListCache(application.UserId);
    }

    public async Task UpdateFilesPathsAsync(int id, string? resumePath, string? coverLetterPath, CancellationToken cancellation = default)
    {
        await dbContext.JobApplications
            .Where(a => a.Id == id)
            .ExecuteUpdateAsync(a => a
                .SetProperty(a => a.ResumeFilePath, a => resumePath ?? a.ResumeFilePath)
                .SetProperty(a => a.CoverLetterFilePath, a => coverLetterPath ?? a.CoverLetterFilePath),
                cancellation);

        RemoveCachedApplicationById(id);
        // TODO: Remove user cached applications
    }

    private async Task<CompanyDto> GetOrCreateCompany(CreateCompanyDto dto, CancellationToken cancellation = default)
    {
        var company = await companyService.GetByNameAsync(dto.Name, cancellation);
        if (company == null)
            company = await companyService.AddAsync(dto, cancellation);

        return company;
    }

    private async Task<JobOfferDto> GetOrCreateJobOffer(CreateJobOfferDto dto, CancellationToken cancellation = default)
    {
        var findDto = new FindJobOfferDto
        {
            ReqId = dto.ReqId,
            CompanyId = dto.CompanyId,
            Title = dto.Title,
            Location = dto.Location,
            DatePosted = dto.DatePosted,
            Url = dto.Url
        };
        var jobOffer = await jobOfferService.FindExistingJobOfferAsync(findDto, cancellation);
        if (jobOffer == null)
            jobOffer = await jobOfferService.AddAsync(dto, cancellation);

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
        await dbContext.ApplicationStatusHistories.AddAsync(statusHistory, cancellation);
    }

    private void StoreInCache(string cacheKey, object? value, int absoluteExpiration, int slidingExpiration)
    {
        var cacheEntryOptions = new MemoryCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(absoluteExpiration),
            SlidingExpiration = TimeSpan.FromMinutes(slidingExpiration)
        };
        memoryCache.Set(cacheKey, value, cacheEntryOptions);
    }

    private void StoreUserListInCache(string cacheKey, object? value)
    {
        StoreInCache(cacheKey, value, absoluteExpiration: 3, slidingExpiration: 1);

        lock (_cacheKeysLock)
        {
            _cacheKeys.Add(cacheKey);
        }
    }

    private void RemoveUserApplicationsListCache(string userId)
    {
        List<string> keysToRemove;

        lock (_cacheKeysLock)
        {
            keysToRemove = _cacheKeys.Where(k => k.StartsWith($"job_applications_user_{userId}")).ToList();
            _cacheKeys.Clear();
        }

        foreach (var key in keysToRemove)
        {
            memoryCache.Remove(key);
        }
    }

    private void RemoveCachedApplicationById(int id)
    {
        var cacheKey = $"job_applications_item_id_{id}";
        memoryCache.Remove(cacheKey);
    }
}
