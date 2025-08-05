using JobApplicationTracker.Api.Data;
using JobApplicationTracker.Api.Exceptions;
using JobApplicationTracker.Api.Extensions.Mapping;
using JobApplicationTracker.Api.Models.DTOs.Company;
using JobApplicationTracker.Api.Models.DTOs.JobApplication;
using JobApplicationTracker.Api.Models.DTOs.JobOffer;
using JobApplicationTracker.Api.Models.Entities;
using JobApplicationTracker.Api.Models.Enums;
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

    public async Task<List<JobApplicationDto>> GetAllAsync()
    {
        return await _dbContext.JobApplications
            .Include(a => a.JobOffer)
                .ThenInclude(o => o!.Company)
            .Select(a => a.ToDto())
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<List<JobApplicationDto>> GetAllByUserIdAsync(string userId)
    {
        return await _dbContext.JobApplications
            .Where(a => a.UserId == userId)
            .Include(a => a.JobOffer)
                .ThenInclude(o => o!.Company)
            .Select(a => a.ToDto())
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<JobApplicationDto?> GetByIdAsync(int id)
    {
        return await _dbContext.JobApplications
            .Include(a => a.JobOffer)
                .ThenInclude(o => o!.Company)
            .Select(a => a.ToDto())
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.Id == id);
    }

    public async Task<JobApplicationDto> AddAsync(CreateJobApplicationDto createDto)
    {
        var jobApplication = createDto.ToModel();

        // TODO: Add backgroud service for file upload

        await _dbContext.JobApplications.AddAsync(jobApplication);
        await _dbContext.SaveChangesAsync();

        var detailedApplication = await _dbContext.JobApplications
            .Include(a => a.JobOffer)
                .ThenInclude(o => o!.Company)
            .FirstAsync(a => a.Id == jobApplication.Id);

        return detailedApplication.ToDto();
    }

    public async Task UpdateAsync(int id, UpdateJobApplicationDto updateDto)
    {
        var jobApplication = await _dbContext.JobApplications.FindAsync(id);
        if (jobApplication == null)
            throw new NotFoundException("Job application", id);

        // TODO: Add backgroud service for file upload

        updateDto.UpdateModel(jobApplication);
        await _dbContext.SaveChangesAsync();
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var deletedApplication = await _dbContext.JobApplications
            .Where(a => a.Id == id)
            .ExecuteDeleteAsync();

        return deletedApplication > 0;
    }    

    public async Task<JobApplicationDto> SubmitApplicationWorkflowAsync(ApplicationWorkflowDto workflowDto)
    {
        using var transaction = await _dbContext.Database.BeginTransactionAsync();
        try
        {
            var company = await GetOrCreateCompany(workflowDto.Company);

            var jobOffer = await GetOrCreateJobOffer(workflowDto.JobOffer with { CompanyId = company.Id });

            var application = await AddAsync(workflowDto.Application with { JobOfferId = jobOffer.Id });

            await AddInitialStatusHistoryAsync(application.Id, application.CurrentStatus, application.ApplicationDate);

            await _dbContext.SaveChangesAsync();

            await transaction.CommitAsync();
            return application;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task UpdateStatusAsync(int id, UpdateApplicationStatusDto updateStatusDto)
    {
        var applicationStatus = updateStatusDto.ToModel(id);
        await _dbContext.ApplicationStatusHistories.AddAsync(applicationStatus);

        var application = await _dbContext.JobApplications.FindAsync(id);
        if (application != null)
        {
            application.CurrentStatus = updateStatusDto.Status;

            if (updateStatusDto.Status == ApplicationStatus.Rejected)
            {
                application.RejectionReason = updateStatusDto.RejectionReason;
                application.RejectionDetails = updateStatusDto.RejectionDetails;
            }
        }

        await _dbContext.SaveChangesAsync();
    }

    private async Task<CompanyDto> GetOrCreateCompany(CreateCompanyDto dto)
    {
        var company = await _companyService.GetByNameAsync(dto.Name);
        if (company == null)
            company = await _companyService.AddAsync(dto);

        return company;
    }

    private async Task<JobOfferDto> GetOrCreateJobOffer(CreateJobOfferDto dto)
    {
        var jobOffer = await _jobOfferService.FindExistingJobOfferAsync(dto.Url, dto.Title, dto.CompanyId);
        if (jobOffer == null)
            jobOffer = await _jobOfferService.AddAsync(dto);

        return jobOffer;
    }

    private async Task AddInitialStatusHistoryAsync(int applicationId, ApplicationStatus status, DateTime date)
    {
        var statusHistory = new ApplicationStatusHistory
        {
            JobApplicationId = applicationId,
            Status = status,
            StatusDate = date
        };
        await _dbContext.ApplicationStatusHistories.AddAsync(statusHistory);
    }
}
