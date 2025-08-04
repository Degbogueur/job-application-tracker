using JobApplicationTracker.Api.Data;
using JobApplicationTracker.Api.Exceptions;
using JobApplicationTracker.Api.Extensions;
using JobApplicationTracker.Api.Extensions.Mapping;
using JobApplicationTracker.Api.Models.DTOs.JobOffer;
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
    public async Task<List<JobOfferDto>> GetAllAsync()
    {
        return await _dbContext.JobOffers
            .Include(o => o.Company)
            .Select(o => o.ToDto())
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<JobOfferDto?> GetByIdAsync(int id)
    {
        return await _dbContext.JobOffers
            .Include(o => o.Company)
            .Select(o => o.ToDto())
            .AsNoTracking()
            .FirstOrDefaultAsync(o => o.Id == id);
    }

    public async Task<JobOfferDto> AddAsync(CreateJobOfferDto createDto)
    {
        var jobOffer = createDto.ToModel();

        await _dbContext.JobOffers.AddAsync(jobOffer);
        await _dbContext.SaveChangesAsync();

        await _dbContext.JobOffers.Entry(jobOffer).Reference(o => o.Company).LoadAsync();

        return jobOffer.ToDto();
    }

    public async Task UpdateAsync(int id, UpdateJobOfferDto updateDto)
    {
        var jobOffer = await _dbContext.JobOffers.FindAsync(id);
        if (jobOffer == null)
            throw new NotFoundException("Job offer", id);

        updateDto.UpdateModel(jobOffer);
        await _dbContext.SaveChangesAsync();
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var deletedJobOffer = await _dbContext.JobOffers
            .Where(o => o.Id == id)
            .ExecuteDeleteAsync();

        return deletedJobOffer > 0;
    }

    public async Task<JobOfferDto?> FindExistingJobOfferAsync(string url, string? title = null, int? companyId = null)
    {
        var normalizedUrl = UrlExtensions.NormalizeUrl(url);

        var jobOffer = await _dbContext.JobOffers
            .Include(o => o.Company)
            .FirstOrDefaultAsync(o => o.NormalizedUrl == normalizedUrl);

        if (jobOffer != null)
            return jobOffer.ToDto();

        if (!string.IsNullOrEmpty(title) && companyId.HasValue)
        {
            jobOffer = await _dbContext.JobOffers
                .Include(o => o.Company)
                .FirstOrDefaultAsync(o => 
                    o.Title.ToLower() == title.ToLower() &&
                    o.CompanyId == companyId.Value);
        }

        return jobOffer?.ToDto();
    }
}
