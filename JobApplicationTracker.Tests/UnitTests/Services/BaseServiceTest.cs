using Hangfire;
using JobApplicationTracker.Api.Data;
using JobApplicationTracker.Api.Services;
using JobApplicationTracker.Tests.UnitTests.Fixtures;
using Microsoft.Extensions.Caching.Memory;
using Moq;

namespace JobApplicationTracker.Tests.UnitTests.Services;

public class BaseServiceTest : IDisposable
{
    protected readonly TestDbContextFactory _factory;
    protected readonly IMemoryCache _cache;
    protected readonly JobTrackerDbContext _dbContext;

    public BaseServiceTest()
    {
        _factory = new TestDbContextFactory();
        _dbContext = _factory.CreateContext();
        _cache = new MemoryCache(new MemoryCacheOptions());
    }

    protected CompanyService CreateCompanyService()
    {
        return new CompanyService(_dbContext, _cache);
    }

    protected JobOfferService CreateJobOfferService()
    {
        return new JobOfferService(_dbContext, _cache);
    }

    protected JobApplicationService CreateJobApplicationService()
    {
        var companyService = CreateCompanyService();
        var jobOfferService = CreateJobOfferService();
        var backgroundJobMock = new Mock<IBackgroundJobClient>();

        return new JobApplicationService(
            _dbContext, companyService, jobOfferService, _cache, backgroundJobMock.Object);
    }

    public void Dispose()
    {
        _dbContext.Dispose();
        _cache.Dispose();
        _factory.Dispose();
    }
}
