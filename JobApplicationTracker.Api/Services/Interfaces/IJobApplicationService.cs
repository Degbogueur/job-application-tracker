using JobApplicationTracker.Api.Models.DTOs.JobApplication;
using JobApplicationTracker.Api.Models.Results;

namespace JobApplicationTracker.Api.Services.Interfaces;

public interface IJobApplicationService
{
    Task<PagedResult<JobApplicationDto>> GetAllAsync(PaginationParameters parameters, CancellationToken cancellation);
    Task<PagedResult<JobApplicationDto>> GetAllByUserIdAsync(
        string userId, PaginationParameters parameters, CancellationToken cancellation);
    Task<JobApplicationDto?> GetByIdAsync(int id, CancellationToken cancellation);
    Task<JobApplicationDto> AddAsync(CreateJobApplicationDto createDto, CancellationToken cancellation);
    Task UpdateAsync(int id, UpdateJobApplicationDto updateDto, CancellationToken cancellation);
    Task<bool> DeleteAsync(int id, CancellationToken cancellation);
    Task<JobApplicationDto> SubmitApplicationWorkflowAsync(ApplicationWorkflowDto workflowDto, CancellationToken cancellation);
    Task UpdateStatusAsync(int id, UpdateApplicationStatusDto updateStatusDto, CancellationToken cancellation);
    Task UpdateFilesPathsAsync(int id, string? resumePath, string? coverLetterPath, CancellationToken cancellation);
}
