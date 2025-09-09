using FluentAssertions;
using JobApplicationTracker.Api.Exceptions;
using JobApplicationTracker.Api.Models.DTOs.Company;
using JobApplicationTracker.Api.Models.Results;
using Microsoft.EntityFrameworkCore;
using static JobApplicationTracker.Tests.UnitTests.Fixtures.TestDataBuilders;

namespace JobApplicationTracker.Tests.UnitTests.Services;

public class CompanyServiceTests : BaseServiceTest
{
    [Fact]
    public async Task AddAsync_ShouldInsertCompany()
    {
        // Arrange
        var service = CreateCompanyService();
        var dto = CompanyFakers.GenerateCreateCompanyDto();

        // Act
        var result = await service.AddAsync(dto);

        // Assert
        result.Should().NotBeNull();
        result.Name.Should().Be(dto.Name);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnCompany_WhenExists()
    {
        // Arrange
        var company = CompanyFakers.GetCompanyFaker().Generate();
        await _dbContext.Companies.AddAsync(company);
        await _dbContext.SaveChangesAsync();
        
        var service = CreateCompanyService();

        // Act
        var result = await service.GetByIdAsync(company.Id);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().Be(company.Id);
        result.Name.Should().Be(company.Name);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnNull_WhenNotExists()
    {
        // Arrange
        var service = CreateCompanyService();

        // Act
        var result = await service.GetByIdAsync(int.MaxValue);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnAllCompanies_WhenExist()
    {
        // Arrange
        var companies = CompanyFakers.GetCompanyFaker().Generate(10);
        await _dbContext.Companies.AddRangeAsync(companies);
        await _dbContext.SaveChangesAsync();

        var service = CreateCompanyService();

        // Act
        var result = await service.GetAllAsync(new PaginationParameters());

        // Assert
        result.TotalCount.Should().Be(10);
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnNoItems_WhenNotExist()
    {
        // Arrange
        var service = CreateCompanyService();

        // Act
        var result = await service.GetAllAsync(new PaginationParameters());

        // Assert
        result.TotalCount.Should().Be(0);
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnNoItems_WhenPageOutOfRange()
    {
        // Arrange
        var companies = CompanyFakers.GetCompanyFaker().Generate(10);
        await _dbContext.Companies.AddRangeAsync(companies);
        await _dbContext.SaveChangesAsync();

        var service = CreateCompanyService();

        // Act
        var result = await service.GetAllAsync(new PaginationParameters { Page = 2 });

        // Assert
        result.TotalCount.Should().Be(10);
        //result.Items.Count().Should().Be(0);
        //result.Items.Should().HaveCount(0);
        result.Items.Should().BeEmpty();
    }

    [Fact]
    public async Task GetByNameAsync_ShouldReturnCompany_WhenExists()
    {
        // Arrange
        var company = CompanyFakers.GetCompanyFaker().Generate();
        await _dbContext.Companies.AddAsync(company);
        await _dbContext.SaveChangesAsync();

        var service = CreateCompanyService();

        // Act
        var result = await service.GetByNameAsync(company.Name);

        // Assert
        result.Should().NotBeNull();
        result.Name.Should().Be(company.Name);
        result.Id.Should().Be(company.Id);
    }

    [Fact]
    public async Task GetByNameAsync_ShouldReturnNull_WhenNotExists()
    {
        // Arrange
        var service = CreateCompanyService();

        // Act
        var result = await service.GetByNameAsync(Guid.NewGuid().ToString());

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task UpdateAsync_ShouldUpdateValues_WhenExist()
    {
        // Arrange
        var company = CompanyFakers.GetCompanyFaker().Generate();
        await _dbContext.Companies.AddAsync(company);
        await _dbContext.SaveChangesAsync();

        var updateDto = new UpdateCompanyDto(
            "Microsoft",
            "https://www.microsoft.com/",
            "Technology",
            null
        );
        var service = CreateCompanyService();

        // Act
        await service.UpdateAsync(company.Id, updateDto);
        var result = await _dbContext.Companies.FindAsync(company.Id);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().Be(company.Id);
        result.Name.Should().Be(updateDto.Name);
        result.WebSite.Should().Be(updateDto.WebSite);
        result.Industry.Should().Be(updateDto.Industry);
    }

    [Fact]
    public async Task UpdateAsync_ShouldThrowException_WhenCompanyNotFound()
    {
        // Arrange
        var service = CreateCompanyService();
        var updateDto = new UpdateCompanyDto(
            "Microsoft",
            "https://www.microsoft.com/",
            "Technology",
            null
        );
        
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

        var service = CreateCompanyService();

        // Act
        var result = await service.DeleteAsync(company.Id);
        var deletedCompany = await _dbContext.Companies
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == company.Id);

        // Assert
        result.Should().BeTrue();
        deletedCompany.Should().BeNull();
    }

    [Fact]
    public async Task DeleteAsync_ShouldReturnFalse_WhenNotFound()
    {
        // Arrange
        var id = int.MaxValue;
        var service = CreateCompanyService();

        // Act
        var result = await service.DeleteAsync(id);
        var deletedCompany = await _dbContext.Companies
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id);

        // Assert
        result.Should().BeFalse();
        deletedCompany.Should().BeNull();
    }

    [Fact]
    public async Task SearchByNameAsync_ShouldReturnNoItems_WhenSearchValueIsEmpty()
    {
        // Arrange
        var service = CreateCompanyService();

        // Act
        var result = await service.SearchByNameAsync(string.Empty);

        // Assert
        result.Should().NotBeNull();
        result.Should().BeEmpty();
    }

    [Fact]
    public async Task SearchByNameAsync_ShouldReturnNoItems_WhenSearchValueLengthIsLessThanThree()
    {
        // Arrange
        var company = CompanyFakers.GetCompanyFaker().Generate();
        await _dbContext.Companies.AddAsync(company);
        await _dbContext.SaveChangesAsync();

        var companyName = company.Name.Substring(0, 2);
        var service = CreateCompanyService();

        // Act
        var result = await service.SearchByNameAsync(companyName);

        // Assert
        result.Should().NotBeNull();
        result.Should().BeEmpty();
    }

    [Fact]
    public async Task SearchByNameAsync_ShouldReturnCompany()
    {
        // Arrange
        var company = CompanyFakers.GetCompanyFaker().Generate();
        await _dbContext.Companies.AddAsync(company);
        await _dbContext.SaveChangesAsync();

        var companyName = company.Name.Substring(0, 4);
        var service = CreateCompanyService();

        // Act
        var result = await service.SearchByNameAsync(companyName);

        // Assert
        result.Should().NotBeNull();
        result.Should().NotBeEmpty();
        result.Should().HaveCountGreaterThan(0);
        result.ForEach(c => c.Name.Should().Contain(companyName));
    }
}
