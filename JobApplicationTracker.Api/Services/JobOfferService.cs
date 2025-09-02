using JobApplicationTracker.Api.Data;
using JobApplicationTracker.Api.Exceptions;
using JobApplicationTracker.Api.Extensions;
using JobApplicationTracker.Api.Extensions.Mapping;
using JobApplicationTracker.Api.Models.DTOs.JobOffer;
using JobApplicationTracker.Api.Models.Results;
using JobApplicationTracker.Api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace JobApplicationTracker.Api.Services;

public class JobOfferService(JobTrackerDbContext dbContext, IMemoryCache memoryCache) : IJobOfferService
{
    private const int CACHE_MAX_PAGES = 2;
    private readonly HashSet<string> _cacheKeys = [];
    private readonly object _cacheKeysLock = new();

    public async Task<PagedResult<JobOfferDto>> GetAllAsync(
        PaginationParameters parameters, CancellationToken cancellation = default)
    {
        if (parameters.Page <= CACHE_MAX_PAGES)
        {
            var cacheKey = $"job_offers_list_page_{parameters.Page}_size_{parameters.PageSize}";

            if (memoryCache.TryGetValue(cacheKey, out var result) &&
                result is PagedResult<JobOfferDto> cachedOffers)
            {
                return cachedOffers;
            }

            var jobOffers = await dbContext.JobOffers
                .Include(o => o.Company)
                .Select(o => o.ToDto())
                .AsNoTracking()
                .ToPagedResultAsync(parameters.Page, parameters.PageSize, cancellation);

            StoreListInCache(cacheKey, jobOffers);
            return jobOffers;
        }

        return await dbContext.JobOffers
            .Include(o => o.Company)
            .Select(o => o.ToDto())
            .AsNoTracking()
            .ToPagedResultAsync(parameters.Page, parameters.PageSize, cancellation);
    }

    public async Task<JobOfferDto?> GetByIdAsync(int id, CancellationToken cancellation = default)
    {
        var cacheKey = $"job_offers_item_id_{id}";

        if (!memoryCache.TryGetValue(cacheKey, out JobOfferDto? jobOffer))
        {
            jobOffer = await dbContext.JobOffers
                .Include(o => o.Company)
                .Select(o => o.ToDto())
                .AsNoTracking()
                .FirstOrDefaultAsync(o => o.Id == id, cancellation);

            if (jobOffer != null)
            {
                StoreInCache(cacheKey, jobOffer, absoluteExpiration: 5, slidingExpiration: 2);
            }
        }

        return jobOffer;
    }

    public async Task<JobOfferDto> AddAsync(CreateJobOfferDto createDto, CancellationToken cancellation = default)
    {
        var jobOffer = createDto.ToModel();

        await dbContext.JobOffers.AddAsync(jobOffer, cancellation);
        await dbContext.SaveChangesAsync(cancellation);

        await dbContext.JobOffers.Entry(jobOffer).Reference(o => o.Company).LoadAsync(cancellation);

        RemoveJobOffersListCache();

        return jobOffer.ToDto();
    }

    public async Task UpdateAsync(int id, UpdateJobOfferDto updateDto, CancellationToken cancellation = default)
    {
        var jobOffer = await dbContext.JobOffers.FirstOrDefaultAsync(o => o.Id == id, cancellation);
        if (jobOffer == null)
            throw new NotFoundException("Job offer", id);

        updateDto.UpdateModel(jobOffer);
        await dbContext.SaveChangesAsync(cancellation);

        RemoveCachedJobOfferById(id);
        RemoveJobOffersListCache();
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellation = default)
    {
        var deletedJobOffer = await dbContext.JobOffers
            .Where(o => o.Id == id)
            .ExecuteDeleteAsync(cancellation);

        var isDeleted = deletedJobOffer > 0;

        if (isDeleted)
        {
            RemoveCachedJobOfferById(id);
            RemoveJobOffersListCache();
        }

        return isDeleted;
    }

    public async Task<JobOfferDto?> FindExistingJobOfferAsync(string url, string? title = null, int? companyId = null, CancellationToken cancellation = default)
    {
        var normalizedUrl = url.NormalizeUrl();

        var jobOffer = await dbContext.JobOffers
            .Include(o => o.Company)
            .FirstOrDefaultAsync(o => o.NormalizedUrl == normalizedUrl, cancellation);

        if (jobOffer != null)
            return jobOffer.ToDto();

        if (!string.IsNullOrEmpty(title) && companyId.HasValue)
        {
            jobOffer = await dbContext.JobOffers
                .Include(o => o.Company)
                .FirstOrDefaultAsync(o => 
                    o.Title.ToLower() == title.ToLower() &&
                    o.CompanyId == companyId.Value, cancellation);
        }

        return jobOffer?.ToDto();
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

    private void StoreListInCache(string cacheKey, object? value)
    {
        StoreInCache(cacheKey, value, absoluteExpiration: 10, slidingExpiration: 2);

        lock (_cacheKeysLock)
        {
            _cacheKeys.Add(cacheKey);
        }
    }

    private void RemoveJobOffersListCache()
    {
        List<string> keysToRemove;

        lock (_cacheKeysLock)
        {
            keysToRemove = _cacheKeys.ToList();
            _cacheKeys.Clear();
        }

        foreach (var key in keysToRemove)
        {
            memoryCache.Remove(key);
        }
    }

    private void RemoveCachedJobOfferById(int id)
    {
        var cacheKey = $"job_offers_item_id_{id}";
        memoryCache.Remove(cacheKey);
    }
}
