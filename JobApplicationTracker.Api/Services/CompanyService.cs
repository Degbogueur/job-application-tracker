using JobApplicationTracker.Api.Data;
using JobApplicationTracker.Api.Exceptions;
using JobApplicationTracker.Api.Extensions.Mapping;
using JobApplicationTracker.Api.Models.DTOs.Company;
using JobApplicationTracker.Api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace JobApplicationTracker.Api.Services;

public class CompanyService : ICompanyService
{
    private readonly JobTrackerDbContext _dbContext;

    public CompanyService(JobTrackerDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<List<CompanyDto>> GetAllAsync(CancellationToken cancellation = default)
    {
        return await _dbContext.Companies
            .Select(c => c.ToDto())
            .AsNoTracking()
            .ToListAsync(cancellation);
    }

    public async Task<CompanyDto?> GetByIdAsync(int id, CancellationToken cancellation = default)
    {
        return await _dbContext.Companies
            .Select(c => c.ToDto())
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id, cancellation);
    }

    public async Task<List<CompanySearchDto>> SearchByNameAsync(string name, CancellationToken cancellation = default)
    {
        return await _dbContext.Companies
            .Select(c => c.ToSearchDto())
            .Where(c => c.Name.ToLower().Contains(name.ToLower()))
            .AsNoTracking()
            .ToListAsync(cancellation);
    }

    public async Task<CompanyDto?> GetByNameAsync(string name, CancellationToken cancellation = default)
    {
        return await _dbContext.Companies
            .Select(c => c.ToDto())
            .FirstOrDefaultAsync(c => c.Name.Equals(name), cancellation);
    }

    public async Task<CompanyDto> AddAsync(CreateCompanyDto createDto, CancellationToken cancellation = default)
    {
        var company = createDto.ToModel();
        await _dbContext.Companies.AddAsync(company, cancellation);
        await _dbContext.SaveChangesAsync(cancellation);

        return company.ToDto();
    }

    public async Task UpdateAsync(int id, UpdateCompanyDto updateDto, CancellationToken cancellation = default)
    {
        var company = await _dbContext.Companies.FirstOrDefaultAsync(c => c.Id == id, cancellation);
        if (company == null)
            throw new NotFoundException("Company", id);

        updateDto.UpdateModel(company);
        await _dbContext.SaveChangesAsync(cancellation);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellation = default)
    {
        var deletedCompany = await _dbContext.Companies
            .Where(c => c.Id == id)
            .ExecuteDeleteAsync(cancellation);

        return deletedCompany > 0;
    }
}
