using JobApplicationTracker.Api.Data;
using JobApplicationTracker.Api.Exceptions;
using JobApplicationTracker.Api.Extensions;
using JobApplicationTracker.Api.Extensions.Mapping;
using JobApplicationTracker.Api.Models.DTOs.Company;
using JobApplicationTracker.Api.Models.Results;
using JobApplicationTracker.Api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace JobApplicationTracker.Api.Services;

public class CompanyService(JobTrackerDbContext dbContext, IMemoryCache memoryCache) : ICompanyService
{
    private const int CACHE_MAX_PAGES = 2;
    private readonly HashSet<string> _cacheKeys = [];
    private readonly object _cacheKeysLock = new();

    public async Task<PagedResult<CompanyDto>> GetAllAsync(
        PaginationParameters parameters, CancellationToken cancellation = default)
    {
        if (parameters.Page <= CACHE_MAX_PAGES)
        {
            var cacheKey = $"companies_list_page_{parameters.Page}_size_{parameters.PageSize}";

            if (memoryCache.TryGetValue(cacheKey, out var cachedResult) && 
                cachedResult is PagedResult<CompanyDto> cachedCompanies)
            {
                return cachedCompanies;                
            }

            var companies = await dbContext.Companies
                .Select(c => c.ToDto())
                .AsNoTracking()
                .ToPagedResultAsync(parameters.Page, parameters.PageSize, cancellation);

            StoreListInCache(cacheKey, companies);
            return companies;
        }

        return await dbContext.Companies
            .Select(c => c.ToDto())
            .AsNoTracking()
            .ToPagedResultAsync(parameters.Page, parameters.PageSize, cancellation);
    }

    public async Task<CompanyDto?> GetByIdAsync(int id, CancellationToken cancellation = default)
    {
        var cacheKey = $"companies_item_id_{id}";

        if (!memoryCache.TryGetValue(cacheKey, out CompanyDto? company))
        {
            company = await dbContext.Companies
                .Where(c => c.Id == id)
                .Select(c => c.ToDto())
                .AsNoTracking()
                .FirstOrDefaultAsync(cancellation);

            if (company != null)
            { 
                StoreInCache(cacheKey, company, absoluteExpiration: 5, slidingExpiration: 2);
            }
        }

        return company;
    }

    public async Task<List<CompanySearchDto>> SearchByNameAsync(string name, CancellationToken cancellation = default)
    {
        if (string.IsNullOrWhiteSpace(name) || name.Length < 3)
        {
            return new List<CompanySearchDto>();
        }

        var normalizedName = name.ToLower();
        var cacheKey = $"companies_search_name_{normalizedName}";

        if (memoryCache.TryGetValue(cacheKey, out var cachedResult) && cachedResult is List<CompanySearchDto> cachedCompanies)
        {
            return cachedCompanies;
        }

        var companies = await dbContext.Companies
            .Where(c => c.Name.ToLower().Contains(normalizedName))
            .OrderBy(c => c.Name)
            .Select(c => c.ToSearchDto())
            .Take(10)
            .AsNoTracking()
            .ToListAsync(cancellation);

        StoreInCache(cacheKey, companies, absoluteExpiration: 2, slidingExpiration: 1);
        return companies;
    }

    public async Task<CompanyDto?> GetByNameAsync(string name, CancellationToken cancellation = default)
    {
        var normalizedName = name.ToLower();
        var cacheKey = $"companies_item_name_{normalizedName}";

        if (!memoryCache.TryGetValue(cacheKey, out CompanyDto? company))
        {
            company = await dbContext.Companies
                .Where(c => c.Name.ToLower().Equals(normalizedName))
                .Select(c => c.ToDto())
                .AsNoTracking()
                .FirstOrDefaultAsync(cancellation);

            if (company != null)
            {
                StoreInCache(cacheKey, company, absoluteExpiration: 5, slidingExpiration: 2);
            }
        }
        return company;
    }

    public async Task<CompanyDto> AddAsync(CreateCompanyDto createDto, CancellationToken cancellation = default)
    {
        var company = createDto.ToModel();
        await dbContext.Companies.AddAsync(company, cancellation);
        await dbContext.SaveChangesAsync(cancellation);

        RemoveCompaniesListCache();

        return company.ToDto();
    }

    public async Task UpdateAsync(int id, UpdateCompanyDto updateDto, CancellationToken cancellation = default)
    {
        var company = await dbContext.Companies.FirstOrDefaultAsync(c => c.Id == id, cancellation);
        if (company == null)
            throw new NotFoundException("Company", id);

        string companyName = company.Name;
        updateDto.UpdateModel(company);
        await dbContext.SaveChangesAsync(cancellation);

        RemoveCachedCompanyById(id);
        RemoveCachedCompanyByName(companyName);
        RemoveCompaniesListCache();
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellation = default)
    {
        var deletedCompany = await dbContext.Companies
            .Where(c => c.Id == id)
            .ExecuteDeleteAsync(cancellation);

        var isDeleted = deletedCompany > 0;

        if (isDeleted)
        {
            RemoveCachedCompanyById(id);
            RemoveCompaniesListCache();
        }

        return isDeleted;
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
        
    private void RemoveCompaniesListCache()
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

    private void RemoveCachedCompanyById(int id)
    {
        var cacheKey = $"companies_item_id_{id}";
        memoryCache.Remove(cacheKey);
    }

    private void RemoveCachedCompanyByName(string name)
    {
        var normalizedName = name.ToLower();
        var cacheKey = $"companies_item_name_{normalizedName}";
        memoryCache.Remove(cacheKey);
    }
}
