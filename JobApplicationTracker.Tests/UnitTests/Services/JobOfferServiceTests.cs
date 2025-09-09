using FluentAssertions;
using JobApplicationTracker.Api.Exceptions;
using JobApplicationTracker.Api.Models.DTOs.JobOffer;
using JobApplicationTracker.Api.Models.Results;
using Microsoft.EntityFrameworkCore;
using static JobApplicationTracker.Tests.UnitTests.Fixtures.TestDataBuilders;

namespace JobApplicationTracker.Tests.UnitTests.Services;

public class JobOfferServiceTests : BaseServiceTest
{
    [Fact]
    public async Task AddAsync_ShouldInsertJobOffer()
    {
        // Arrange
        var company = CompanyFakers.GetCompanyFaker().Generate();
        await _dbContext.Companies.AddAsync(company);
        await _dbContext.SaveChangesAsync();

        var service = CreateJobOfferService();
        var dto = JobOfferFakers.GenerateCreateJobOfferDto(company.Id);

        // Act
        var result = await service.AddAsync(dto);

        // Assert
        result.Should().NotBeNull();
        result.Title.Should().Be(dto.Title);
        result.Company.Should().NotBeNull();
        result.Company.Id.Should().Be(company.Id);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnJobOffer_WhenExists()
    {
        // Arrange
        var company = CompanyFakers.GetCompanyFaker().Generate();
        await _dbContext.Companies.AddAsync(company);
        await _dbContext.SaveChangesAsync();

        var jobOffer = JobOfferFakers.GetJobOfferFaker(company.Id).Generate();
        await _dbContext.JobOffers.AddAsync(jobOffer);
        await _dbContext.SaveChangesAsync();

        var service = CreateJobOfferService();

        // Act
        var result = await service.GetByIdAsync(jobOffer.Id);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().Be(jobOffer.Id);
        result.Title.Should().Be(jobOffer.Title);
        result.Company.Should().NotBeNull();
        result.Company.Id.Should().Be(company.Id);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnNull_WhenNotExists()
    {
        // Arrange
        var service = CreateJobOfferService();

        // Act
        var result = await service.GetByIdAsync(int.MaxValue);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnAllJobOffers_WhenExist()
    {
        // Arrange
        var company = CompanyFakers.GetCompanyFaker().Generate();
        await _dbContext.Companies.AddAsync(company);
        await _dbContext.SaveChangesAsync();

        var jobOffers = JobOfferFakers.GetJobOfferFaker(company.Id).Generate(5);
        await _dbContext.JobOffers.AddRangeAsync(jobOffers);
        await _dbContext.SaveChangesAsync();

        var service = CreateJobOfferService();

        // Act
        var result = await service.GetAllAsync(new PaginationParameters());

        // Assert
        result.TotalCount.Should().Be(5);
        result.Items.Should().HaveCount(5);
        result.Items.All(jo => jo.Company != null).Should().BeTrue();
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnNoItems_WhenNotExist()
    {
        // Arrange
        var service = CreateJobOfferService();

        // Act
        var result = await service.GetAllAsync(new PaginationParameters());

        // Assert
        result.TotalCount.Should().Be(0);
        result.Items.Should().BeEmpty();
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnNoItems_WhenPageOutOfRange()
    {
        // Arrange
        var company = CompanyFakers.GetCompanyFaker().Generate();
        await _dbContext.Companies.AddAsync(company);
        await _dbContext.SaveChangesAsync();

        var jobOffers = JobOfferFakers.GetJobOfferFaker(company.Id).Generate(5);
        await _dbContext.JobOffers.AddRangeAsync(jobOffers);
        await _dbContext.SaveChangesAsync();

        var service = CreateJobOfferService();

        // Act
        var result = await service.GetAllAsync(new PaginationParameters { Page = 2 });

        // Assert
        result.TotalCount.Should().Be(5);
        result.Items.Should().BeEmpty();
    }

    [Fact]
    public async Task UpdateAsync_ShouldUpdateValues_WhenExist()
    {
        // Arrange
        var company = CompanyFakers.GetCompanyFaker().Generate();
        await _dbContext.Companies.AddAsync(company);
        await _dbContext.SaveChangesAsync();

        var jobOffer = JobOfferFakers.GetJobOfferFaker(company.Id).Generate();
        await _dbContext.JobOffers.AddAsync(jobOffer);
        await _dbContext.SaveChangesAsync();

        var updateDto = JobOfferFakers.GenerateUpdateJobOfferDto(company.Id);

        var service = CreateJobOfferService();

        // Act
        await service.UpdateAsync(jobOffer.Id, updateDto);
        var result = await _dbContext.JobOffers.FindAsync(jobOffer.Id);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().Be(jobOffer.Id);
        result.ReqId.Should().Be(updateDto.ReqId);
        result.Title.Should().Be(updateDto.Title);
        result.Description.Should().Be(updateDto.Description);
        result.Url.Should().Be(updateDto.Url);
        result.Source.Should().Be(updateDto.Source);
        result.Location.Should().Be(updateDto.Location);
        result.SalaryMin.Should().Be(updateDto.SalaryMin);
        result.SalaryMax.Should().Be(updateDto.SalaryMax);
        result.CompanyId.Should().Be(company.Id);
    }

    [Fact]
    public async Task UpdateAsync_ShouldThrowException_WhenNotFound()
    {
        // Arrange
        var service = CreateJobOfferService();
        var updateDto = JobOfferFakers.GenerateUpdateJobOfferDto();

        // Act & Assert
        await FluentActions
            .Invoking(() => service.UpdateAsync(int.MaxValue, updateDto))
            .Should()
            .ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task DeleteAsync_ShouldReturnTrue_WhenDeleted()
    {
        // Arrange
        var company = CompanyFakers.GetCompanyFaker().Generate();
        await _dbContext.Companies.AddAsync(company);
        await _dbContext.SaveChangesAsync();

        var jobOffer = JobOfferFakers.GetJobOfferFaker(company.Id).Generate();
        await _dbContext.JobOffers.AddAsync(jobOffer);
        await _dbContext.SaveChangesAsync();

        var service = CreateJobOfferService();

        // Act
        var result = await service.DeleteAsync(jobOffer.Id);
        var deletedJobOffer = await _dbContext.JobOffers
            .AsNoTracking()
            .FirstOrDefaultAsync(jo => jo.Id == jobOffer.Id);

        // Assert
        result.Should().BeTrue();
        deletedJobOffer.Should().BeNull();
    }

    [Fact]
    public async Task DeleteAsync_ShouldReturnFalse_WhenNotFound()
    {
        // Arrange
        var service = CreateJobOfferService();

        // Act
        var result = await service.DeleteAsync(int.MaxValue);
        var deletedJobOffer = await _dbContext.JobOffers
            .AsNoTracking()
            .FirstOrDefaultAsync(jo => jo.Id == int.MaxValue);

        // Assert
        result.Should().BeFalse();
        deletedJobOffer.Should().BeNull();
    }

    [Fact]
    public async Task FindExistingByReqIdAsync_ShouldReturnCompany_WhenExists()
    {
        // Arrange
        var company = CompanyFakers.GetCompanyFaker().Generate();
        await _dbContext.Companies.AddAsync(company);
        await _dbContext.SaveChangesAsync();

        var jobOffer = JobOfferFakers.GetJobOfferFaker(company.Id).Generate();
        await _dbContext.JobOffers.AddAsync(jobOffer);
        await _dbContext.SaveChangesAsync();

        var service = CreateJobOfferService();
        var dto = new FindJobOfferDto { ReqId = jobOffer.ReqId, CompanyId = company.Id };

        // Act
        var result = await service.FindExistingJobOfferAsync(dto);

        // Assert
        result.Should().NotBeNull();
        result.Title.Should().Be(jobOffer.Title);
        result.ReqId.Should().Be(jobOffer.ReqId);
        result.Url.Should().Be(jobOffer.Url);
        result.Company.Should().NotBeNull();
        result.Company.Name.Should().Be(company.Name);
    }

    [Fact]
    public async Task FindExistingByCompositeAsync_ShouldReturnCompany_WhenExists()
    {
        // Arrange
        var company = CompanyFakers.GetCompanyFaker().Generate();
        await _dbContext.Companies.AddAsync(company);
        await _dbContext.SaveChangesAsync();

        var jobOffer = JobOfferFakers.GetJobOfferFaker(company.Id).Generate();
        await _dbContext.JobOffers.AddAsync(jobOffer);
        await _dbContext.SaveChangesAsync();

        var service = CreateJobOfferService();
        var dto = new FindJobOfferDto 
        {
            CompanyId = company.Id,
            Title = jobOffer.Title, 
            Location = jobOffer.Location,
            DatePosted = jobOffer.DatePosted
        };

        // Act
        var result = await service.FindExistingJobOfferAsync(dto);

        // Assert
        result.Should().NotBeNull();
        result.Title.Should().Be(jobOffer.Title);
        result.ReqId.Should().Be(jobOffer.ReqId);
        result.Url.Should().Be(jobOffer.Url);
        result.Company.Should().NotBeNull();
        result.Company.Name.Should().Be(company.Name);
    }

    [Fact]
    public async Task FindExistingByUrlAsync_ShouldReturnCompany_WhenExists()
    {
        // Arrange
        var company = CompanyFakers.GetCompanyFaker().Generate();
        await _dbContext.Companies.AddAsync(company);
        await _dbContext.SaveChangesAsync();

        var jobOffer = JobOfferFakers.GetJobOfferFaker(company.Id).Generate();
        await _dbContext.JobOffers.AddAsync(jobOffer);
        await _dbContext.SaveChangesAsync();

        var dto = new FindJobOfferDto { Url = jobOffer.Url };
        var service = CreateJobOfferService();

        // Act
        var result = await service.FindExistingJobOfferAsync(dto);

        // Assert
        result.Should().NotBeNull();
        result.Title.Should().Be(jobOffer.Title);
        result.ReqId.Should().Be(jobOffer.ReqId);
        result.Url.Should().Be(jobOffer.Url);
        result.Company.Should().NotBeNull();
        result.Company.Name.Should().Be(company.Name);
    }

    [Fact]
    public async Task FindExistingByReqIdAsync_ShouldReturnNull_WhenNotExists()
    {
        // Arrange
        var service = CreateJobOfferService();
        var dto = new FindJobOfferDto { ReqId = "REQ12345", CompanyId = int.MaxValue };

        // Act
        var result = await service.FindExistingJobOfferAsync(dto);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task FindExistingByCompositeAsync_ShouldReturnNull_WhenNotExists()
    {
        // Arrange
        var service = CreateJobOfferService();
        var dto = new FindJobOfferDto
        {
            CompanyId = int.MaxValue,
            Title = "Software Developer",
            Location = "Remote",
            DatePosted = DateTime.Today.AddMonths(-2)
        };

        // Act
        var result = await service.FindExistingJobOfferAsync(dto);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task FindExistingByUrlAsync_ShouldReturnNull_WhenNotExists()
    {
        // Arrange
        var service = CreateJobOfferService();
        var dto = new FindJobOfferDto { Url = "https://www.microsoft.com/" };

        // Act
        var result = await service.FindExistingJobOfferAsync(dto);

        // Assert
        result.Should().BeNull();
    }
}
