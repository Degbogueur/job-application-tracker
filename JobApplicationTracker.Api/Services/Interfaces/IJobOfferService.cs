using JobApplicationTracker.Api.Models.DTOs.JobOffer;
using JobApplicationTracker.Api.Models.Results;

namespace JobApplicationTracker.Api.Services.Interfaces;

public interface IJobOfferService
{
    Task<PagedResult<JobOfferDto>> GetAllAsync(PaginationParameters parameters, CancellationToken cancellation);
    Task<JobOfferDto?> GetByIdAsync(int id, CancellationToken cancellation);
    Task<JobOfferDto> AddAsync(CreateJobOfferDto createDto, CancellationToken cancellation);
    Task UpdateAsync(int id, UpdateJobOfferDto updateDto, CancellationToken cancellation);
    Task<bool> DeleteAsync(int id, CancellationToken cancellation);
    Task<JobOfferDto?> FindExistingJobOfferAsync(string url, string? title, int? companyId, CancellationToken cancellation);
}
