using JobApplicationTracker.Api.Models.DTOs.Company;
using JobApplicationTracker.Api.Models.Results;

namespace JobApplicationTracker.Api.Services.Interfaces;

public interface ICompanyService
{
    Task<PagedResult<CompanyDto>> GetAllAsync(PaginationParameters parameters, CancellationToken cancellation);
    Task<CompanyDto?> GetByIdAsync(int id, CancellationToken cancellation);
    Task<List<CompanySearchDto>> SearchByNameAsync(string name, CancellationToken cancellation);
    Task<CompanyDto?> GetByNameAsync(string name, CancellationToken cancellation);
    Task<CompanyDto> AddAsync(CreateCompanyDto createDto, CancellationToken cancellation);
    Task UpdateAsync(int id, UpdateCompanyDto updateDto, CancellationToken cancellation);
    Task<bool> DeleteAsync(int id, CancellationToken cancellation);
}
