using JobApplicationTracker.Api.Models.DTOs.Company;

namespace JobApplicationTracker.Api.Services.Interfaces;

public interface ICompanyService
{
    Task<List<CompanyDto>> GetAllAsync();
    Task<CompanyDto?> GetByIdAsync(int id);
    Task<List<CompanySearchDto>> SearchByNameAsync(string name);
    Task<CompanyDto?> GetByNameAsync(string name);
    Task<CompanyDto> AddAsync(CreateCompanyDto createDto);
    Task UpdateAsync(int id, UpdateCompanyDto updateDto);
    Task<bool> DeleteAsync(int id);
}
