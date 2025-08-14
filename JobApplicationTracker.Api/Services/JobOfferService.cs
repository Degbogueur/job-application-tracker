using JobApplicationTracker.Api.Data;
using JobApplicationTracker.Api.Exceptions;
using JobApplicationTracker.Api.Extensions;
using JobApplicationTracker.Api.Extensions.Mapping;
using JobApplicationTracker.Api.Models.DTOs.JobOffer;
using JobApplicationTracker.Api.Models.Results;
using JobApplicationTracker.Api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace JobApplicationTracker.Api.Services;

public class JobOfferService : IJobOfferService
{
    private readonly JobTrackerDbContext _dbContext;

    public JobOfferService(JobTrackerDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<PagedResult<JobOfferDto>> GetAllAsync(
        PaginationParameters parameters, CancellationToken cancellation = default)
    {
        return await _dbContext.JobOffers
            .Include(o => o.Company)
            .Select(o => o.ToDto())
            .AsNoTracking()
            .ToPagedResultAsync(parameters.Page, parameters.PageSize, cancellation);
    }

    public async Task<JobOfferDto?> GetByIdAsync(int id, CancellationToken cancellation = default)
    {
        return await _dbContext.JobOffers
            .Include(o => o.Company)
            .Select(o => o.ToDto())
            .AsNoTracking()
            .FirstOrDefaultAsync(o => o.Id == id, cancellation);
    }

    public async Task<JobOfferDto> AddAsync(CreateJobOfferDto createDto, CancellationToken cancellation = default)
    {
        var jobOffer = createDto.ToModel();

        await _dbContext.JobOffers.AddAsync(jobOffer, cancellation);
        await _dbContext.SaveChangesAsync(cancellation);

        await _dbContext.JobOffers.Entry(jobOffer).Reference(o => o.Company).LoadAsync(cancellation);

        return jobOffer.ToDto();
    }

    public async Task UpdateAsync(int id, UpdateJobOfferDto updateDto, CancellationToken cancellation = default)
    {
        var jobOffer = await _dbContext.JobOffers.FirstOrDefaultAsync(o => o.Id == id, cancellation);
        if (jobOffer == null)
            throw new NotFoundException("Job offer", id);

        updateDto.UpdateModel(jobOffer);
        await _dbContext.SaveChangesAsync(cancellation);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellation = default)
    {
        var deletedJobOffer = await _dbContext.JobOffers
            .Where(o => o.Id == id)
            .ExecuteDeleteAsync(cancellation);

        return deletedJobOffer > 0;
    }

    public async Task<JobOfferDto?> FindExistingJobOfferAsync(string url, string? title = null, int? companyId = null, CancellationToken cancellation = default)
    {
        var normalizedUrl = url.NormalizeUrl();

        var jobOffer = await _dbContext.JobOffers
            .Include(o => o.Company)
            .FirstOrDefaultAsync(o => o.NormalizedUrl == normalizedUrl, cancellation);

        if (jobOffer != null)
            return jobOffer.ToDto();

        if (!string.IsNullOrEmpty(title) && companyId.HasValue)
        {
            jobOffer = await _dbContext.JobOffers
                .Include(o => o.Company)
                .FirstOrDefaultAsync(o => 
                    o.Title.ToLower() == title.ToLower() &&
                    o.CompanyId == companyId.Value, cancellation);
        }

        return jobOffer?.ToDto();
    }
}
