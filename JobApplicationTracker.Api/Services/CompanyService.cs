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

    public async Task<List<CompanyDto>> GetAllAsync()
    {
        return await _dbContext.Companies
            .Select(c => c.ToDto())
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<CompanyDto?> GetByIdAsync(int id)
    {
        return await _dbContext.Companies
            .Select(c => c.ToDto())
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<List<CompanySearchDto>> SearchByNameAsync(string name)
    {
        return await _dbContext.Companies
            .Select(c => c.ToSearchDto())
            .Where(c => c.Name.ToLower().Contains(name.ToLower()))
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<CompanyDto?> GetByNameAsync(string name)
    {
        return await _dbContext.Companies
            .Select(c => c.ToDto())
            .FirstOrDefaultAsync(c => c.Name.ToLower() == name.ToLower());
    }

    public async Task<CompanyDto> AddAsync(CreateCompanyDto createDto)
    {
        var company = createDto.ToModel();
        await _dbContext.Companies.AddAsync(company);
        await _dbContext.SaveChangesAsync();

        return company.ToDto();
    }

    public async Task UpdateAsync(int id, UpdateCompanyDto updateDto)
    {
        var company = await _dbContext.Companies.FindAsync(id);
        if (company == null)
            throw new NotFoundException("Company", id);

        updateDto.UpdateModel(company);
        await _dbContext.SaveChangesAsync();
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var deletedCompany = await _dbContext.Companies
            .Where(c => c.Id == id)
            .ExecuteDeleteAsync();

        return deletedCompany > 0;
    }
}
