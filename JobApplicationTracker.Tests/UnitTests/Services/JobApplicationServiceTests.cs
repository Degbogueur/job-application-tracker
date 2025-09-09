using Bogus;
using FluentAssertions;
using JobApplicationTracker.Api.Exceptions;
using JobApplicationTracker.Api.Models.DTOs.Company;
using JobApplicationTracker.Api.Models.DTOs.JobApplication;
using JobApplicationTracker.Api.Models.DTOs.JobOffer;
using JobApplicationTracker.Api.Models.Results;
using Microsoft.EntityFrameworkCore;
using static JobApplicationTracker.Tests.UnitTests.Fixtures.TestDataBuilders;

namespace JobApplicationTracker.Tests.UnitTests.Services;

public class JobApplicationServiceTests : BaseServiceTest
{
    [Fact]
    public async Task AddAsync_ShouldInsertJobApplication()
    {
        // Arrange
        var company = CompanyFakers.GetCompanyFaker().Generate();
        await _dbContext.Companies.AddAsync(company);
        await _dbContext.SaveChangesAsync();

        var jobOffer = JobOfferFakers.GetJobOfferFaker(company.Id).Generate();
        await _dbContext.JobOffers.AddAsync(jobOffer);
        await _dbContext.SaveChangesAsync();

        var service = CreateJobApplicationService();
        var dto = JobApplicationFakers.GenerateCreateJobApplicationDto(jobOffer.Id);

        // Act
        var result = await service.AddAsync(dto);

        // Assert
        result.Should().NotBeNull();
        result.JobOffer.Should().NotBeNull();
        result.JobOffer.Company.Should().NotBeNull();
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnJobApplication_WhenExists()
    {
        // Arrange
        var company = CompanyFakers.GetCompanyFaker().Generate();
        await _dbContext.Companies.AddAsync(company);
        await _dbContext.SaveChangesAsync();

        var jobOffer = JobOfferFakers.GetJobOfferFaker(company.Id).Generate();
        await _dbContext.JobOffers.AddAsync(jobOffer);
        await _dbContext.SaveChangesAsync();

        var jobApplication = JobApplicationFakers.GetJobApplicationFaker(jobOffer.Id).Generate();
        await _dbContext.JobApplications.AddAsync(jobApplication);
        await _dbContext.SaveChangesAsync();

        var service = CreateJobApplicationService();
        
        // Act
        var result = await service.GetByIdAsync(jobApplication.Id);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().Be(jobApplication.Id);
        result.JobOffer.Should().NotBeNull();
        result.JobOffer.Title.Should().Be(jobOffer.Title);
        result.JobOffer.Company.Should().NotBeNull();
        result.JobOffer.Company.Name.Should().Be(company.Name);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnNull_WhenNotExists()
    {
        // Arrange
        var service = CreateJobApplicationService();

        // Act
        var result = await service.GetByIdAsync(int.MaxValue);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnAllApplications_WhenExist()
    {
        // Arrange
        var company = CompanyFakers.GetCompanyFaker().Generate();
        await _dbContext.Companies.AddAsync(company);
        await _dbContext.SaveChangesAsync();

        var jobOffer = JobOfferFakers.GetJobOfferFaker(company.Id).Generate();
        await _dbContext.JobOffers.AddAsync(jobOffer);
        await _dbContext.SaveChangesAsync();

        var jobApplications = JobApplicationFakers.GetJobApplicationFaker(jobOffer.Id).Generate(10);
        await _dbContext.JobApplications.AddRangeAsync(jobApplications);
        await _dbContext.SaveChangesAsync();

        var service = CreateJobApplicationService();

        // Act
        var result = await service.GetAllAsync(new PaginationParameters());

        // Assert
        result.Items.Should().NotBeEmpty();
        result.Items.Should().HaveCount(10);
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnNoItems_WhenNotExist()
    {
        // Arrange
        var service = CreateJobApplicationService();

        // Act
        var result = await service.GetAllAsync(new PaginationParameters());

        // Assert
        result.Should().NotBeNull();
        result.Items.Should().BeEmpty();
        result.Items.Should().HaveCount(0);
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnNoItems_WhenPageOutOfRange()
    {
        // Arrange
        var company = CompanyFakers.GetCompanyFaker().Generate();
        await _dbContext.Companies.AddAsync(company);
        await _dbContext.SaveChangesAsync();

        var jobOffer = JobOfferFakers.GetJobOfferFaker(company.Id).Generate();
        await _dbContext.JobOffers.AddAsync(jobOffer);
        await _dbContext.SaveChangesAsync();

        var jobApplications = JobApplicationFakers.GetJobApplicationFaker(jobOffer.Id).Generate(10);
        await _dbContext.JobApplications.AddRangeAsync(jobApplications);
        await _dbContext.SaveChangesAsync();

        var service = CreateJobApplicationService();

        // Act
        var result = await service.GetAllAsync(new PaginationParameters { Page = 2 });

        // Assert
        result.TotalCount.Should().Be(10);
        result.Items.Should().HaveCount(0);
    }

    [Fact]
    public async Task GetAllByUserIdAsync_ShouldReturnAllUserApplications()
    {
        // Arrange
        var company = CompanyFakers.GetCompanyFaker().Generate();
        await _dbContext.Companies.AddAsync(company);
        await _dbContext.SaveChangesAsync();

        string userId = Guid.NewGuid().ToString();

        var jobOffers = JobOfferFakers.GetJobOfferFaker(company.Id).Generate(5);
        await _dbContext.JobOffers.AddRangeAsync(jobOffers);
        await _dbContext.SaveChangesAsync();

        var jobApplications = jobOffers
            .Select(o => JobApplicationFakers.GetJobApplicationFaker(o.Id, userId).Generate())
            .ToList();            
        await _dbContext.JobApplications.AddRangeAsync(jobApplications);
        await _dbContext.SaveChangesAsync();

        var service = CreateJobApplicationService();

        // Act
        var result = await service.GetAllByUserIdAsync(userId, new PaginationParameters());

        // Assert
        result.Items.Should().NotBeEmpty();
        result.Items.Should().HaveCount(5);
    }

    [Fact]
    public async Task GetAllByUserIdAsync_ShouldReturnNoItems_WhenNotExist()
    {
        // Arrange
        var company = CompanyFakers.GetCompanyFaker().Generate();
        await _dbContext.Companies.AddAsync(company);
        await _dbContext.SaveChangesAsync();

        string userId = Guid.NewGuid().ToString();

        var jobOffers = JobOfferFakers.GetJobOfferFaker(company.Id).Generate(5);
        await _dbContext.JobOffers.AddRangeAsync(jobOffers);
        await _dbContext.SaveChangesAsync();

        var jobApplications = jobOffers
            .Select(o => JobApplicationFakers.GetJobApplicationFaker(o.Id, userId).Generate())
            .ToList();
        await _dbContext.JobApplications.AddRangeAsync(jobApplications);
        await _dbContext.SaveChangesAsync();

        var service = CreateJobApplicationService();
        userId = Guid.NewGuid().ToString();

        // Act
        var result = await service.GetAllByUserIdAsync(userId, new PaginationParameters());

        // Assert
        result.Items.Should().NotBeNull();
        result.Items.Should().BeEmpty();
        result.Items.Should().HaveCount(0);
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

        var jobApplication = JobApplicationFakers.GetJobApplicationFaker(jobOffer.Id).Generate();
        await _dbContext.JobApplications.AddAsync(jobApplication);
        await _dbContext.SaveChangesAsync();

        var service = CreateJobApplicationService();
        var dto = JobApplicationFakers.GenerateUpdateJobApplicationDto(jobOffer.Id);

        // Act
        await service.UpdateAsync(jobApplication.Id, dto);
        var result = await _dbContext.JobApplications.FindAsync(jobApplication.Id);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().Be(jobApplication.Id);
        result.JobOfferId.Should().Be(jobOffer.Id);
    }

    [Fact]
    public async Task UpdateAsync_ShouldThrowException_WhenJobApplicationNotFound()
    {
        // Arrange
        var service = CreateJobApplicationService();
        var dto = JobApplicationFakers.GenerateUpdateJobApplicationDto();

        // Act & Assert
        await FluentActions
            .Invoking(() => service.UpdateAsync(int.MaxValue, dto))
            .Should().ThrowAsync<NotFoundException>();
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

        var jobApplication = JobApplicationFakers.GetJobApplicationFaker(jobOffer.Id).Generate();
        await _dbContext.JobApplications.AddAsync(jobApplication);
        await _dbContext.SaveChangesAsync();

        var service = CreateJobApplicationService();

        // Act
        var result = await service.DeleteAsync(jobApplication.Id);
        var deletedJobApplication = await _dbContext.JobApplications
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.Id == jobApplication.Id);

        // Assert
        result.Should().BeTrue();
        deletedJobApplication.Should().BeNull();
    }

    [Fact]
    public async Task DeleteAsync_ShouldReturnFalse_WhenNotFound()
    {
        // Arrange
        var id = int.MaxValue;
        var service = CreateJobApplicationService();

        // Act
        var result = await service.DeleteAsync(id);
        var deletedJobApplication = await _dbContext.JobApplications
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.Id == id);

        // Assert
        result.Should().BeFalse();
        deletedJobApplication.Should().BeNull();
    }

    [Fact]
    public async Task SubmitApplicationWorkflowAsync_WithNewCompanyAndOffer_ShouldInsertApplication()
    {
        // Arrange
        var workflowDto = new ApplicationWorkflowDto(
            Company: CompanyFakers.GenerateCreateCompanyDto(),
            JobOffer: JobOfferFakers.GenerateCreateJobOfferDto(1),
            Application: JobApplicationFakers.GenerateCreateJobApplicationDto(1)
        );
        var service = CreateJobApplicationService();

        // Act
        var result = await service.SubmitApplicationWorkflowAsync(workflowDto);
        var companyCount = await _dbContext.Companies.CountAsync();
        var jobOfferCount = await _dbContext.JobOffers.CountAsync();

        // Assert
        result.Should().NotBeNull();
        result.JobOffer.Should().NotBeNull();
        result.JobOffer.Title.Should().Be(workflowDto.JobOffer.Title);
        result.JobOffer.Company.Should().NotBeNull();
        result.JobOffer.Company.Name.Should().Be(workflowDto.Company.Name);
        companyCount.Should().Be(1);
        jobOfferCount.Should().Be(1);
    }

    [Fact]
    public async Task SubmitApplicationWorkflowAsync_WithExistingCompanyAndOffer_ShouldInsertApplication()
    {
        // Arrange
        var company = CompanyFakers.GetCompanyFaker().Generate();
        await _dbContext.Companies.AddAsync(company);
        await _dbContext.SaveChangesAsync();

        var jobOffer = JobOfferFakers.GetJobOfferFaker(company.Id).Generate();
        await _dbContext.JobOffers.AddAsync(jobOffer);
        await _dbContext.SaveChangesAsync();

        var companyDto = new CreateCompanyDto
            (company.Name, company.WebSite, company.Industry, company.Location);

        var jobOfferDto = new CreateJobOfferDto(
            jobOffer.ReqId, jobOffer.Title, jobOffer.Description, jobOffer.Url,
            jobOffer.Source, jobOffer.DatePosted, jobOffer.ApplicationDeadline,
            jobOffer.Location, jobOffer.SalaryMin, jobOffer.SalaryMax, jobOffer.CompanyId);

        var workflowDto = new ApplicationWorkflowDto(
            companyDto, 
            jobOfferDto,
            JobApplicationFakers.GenerateCreateJobApplicationDto(jobOffer.Id)
        );
        var service = CreateJobApplicationService();

        // Act
        var result = await service.SubmitApplicationWorkflowAsync(workflowDto);
        var companyCount = await _dbContext.Companies.CountAsync();
        var jobOfferCount = await _dbContext.JobOffers.CountAsync();

        // Assert
        result.Should().NotBeNull();
        result.JobOffer.Should().NotBeNull();
        result.JobOffer.Title.Should().Be(workflowDto.JobOffer.Title);
        result.JobOffer.Company.Should().NotBeNull();
        result.JobOffer.Company.Name.Should().Be(workflowDto.Company.Name);
        companyCount.Should().Be(1);
        jobOfferCount.Should().Be(1);
    }

    [Fact]
    public async Task UpdateStatusAsync_ShouldUpdateValues()
    {
        // Arrange
        var company = CompanyFakers.GetCompanyFaker().Generate();
        await _dbContext.Companies.AddAsync(company);
        await _dbContext.SaveChangesAsync();

        var jobOffer = JobOfferFakers.GetJobOfferFaker(company.Id).Generate();
        await _dbContext.JobOffers.AddAsync(jobOffer);
        await _dbContext.SaveChangesAsync();

        var jobApplication = JobApplicationFakers.GetJobApplicationFaker(jobOffer.Id).Generate();
        await _dbContext.JobApplications.AddAsync(jobApplication);
        await _dbContext.SaveChangesAsync();

        var updateDto = JobApplicationFakers.GenerateUpdateApplicationStatusDto();
        var service = CreateJobApplicationService();

        // Act
        await service.UpdateStatusAsync(jobApplication.Id, updateDto);
        var updatedApplication = await _dbContext.JobApplications.FindAsync(jobApplication.Id);

        // Assert
        updatedApplication.Should().NotBeNull();
        updatedApplication.Id.Should().Be(jobApplication.Id);
        updatedApplication.CurrentStatus.Should().Be(updateDto.Status);
    }

    [Fact]
    public async Task UpdateStatusAsync_ShouldFail_WhenNotFound()
    {
        // Arrange
        var updateDto = JobApplicationFakers.GenerateUpdateApplicationStatusDto();
        var service = CreateJobApplicationService();

        // Act
        await service.UpdateStatusAsync(int.MaxValue, updateDto);
        var updatedApplication = await _dbContext.JobApplications.FindAsync(int.MaxValue);

        // Assert
        updatedApplication.Should().BeNull();
    }

    [Fact]
    public async Task UpdateFilesPathsAsync_ShouldSucceed_WhenExists()
    {
        // Arrange
        var company = CompanyFakers.GetCompanyFaker().Generate();
        await _dbContext.Companies.AddAsync(company);
        await _dbContext.SaveChangesAsync();

        var jobOffer = JobOfferFakers.GetJobOfferFaker(company.Id).Generate();
        await _dbContext.JobOffers.AddAsync(jobOffer);
        await _dbContext.SaveChangesAsync();

        var jobApplication = JobApplicationFakers.GetJobApplicationFaker(jobOffer.Id).Generate();
        await _dbContext.JobApplications.AddAsync(jobApplication);
        await _dbContext.SaveChangesAsync();

        var service = CreateJobApplicationService();
        var filePath = new Faker().System.FilePath();

        // Act
        await service.UpdateFilesPathsAsync(jobApplication.Id, filePath, filePath);
        var updatedApplication = await _dbContext.JobApplications
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.Id == jobApplication.Id);

        // Assert
        updatedApplication.Should().NotBeNull();
        updatedApplication.Id.Should().Be(jobApplication.Id);
        updatedApplication.ResumeFilePath.Should().Be(filePath);
        updatedApplication.CoverLetterFilePath.Should().Be(filePath);
    }

    [Fact]
    public async Task UpdateFilesPathsAsync_ShouldFail_WhenNotFound()
    {
        // Arrange
        var service = CreateJobApplicationService();
        var filePath = new Faker().System.FilePath();

        // Act
        await service.UpdateFilesPathsAsync(int.MaxValue, filePath, filePath);
        var updatedApplication = await _dbContext.JobApplications
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.Id == int.MaxValue);

        // Assert
        updatedApplication.Should().BeNull();
    }
}
