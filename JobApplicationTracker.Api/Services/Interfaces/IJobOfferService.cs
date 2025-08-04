using JobApplicationTracker.Api.Models.DTOs.JobOffer;

namespace JobApplicationTracker.Api.Services.Interfaces;

public interface IJobOfferService
{
    Task<List<JobOfferDto>> GetAllAsync();
    Task<JobOfferDto?> GetByIdAsync(int id);
    Task<JobOfferDto> AddAsync(CreateJobOfferDto createDto);
    Task UpdateAsync(int id, UpdateJobOfferDto updateDto);
    Task<bool> DeleteAsync(int id);
    Task<JobOfferDto?> FindExistingJobOfferAsync(string url, string? title, int? companyId);
}
