using JobApplicationTracker.Api.Models.DTOs.JobApplication;

namespace JobApplicationTracker.Api.Services.Interfaces;

public interface IJobApplicationService
{
    Task<List<JobApplicationDto>> GetAllAsync(CancellationToken cancellation);
    Task<List<JobApplicationDto>> GetAllByUserIdAsync(string userId, CancellationToken cancellation);
    Task<JobApplicationDto?> GetByIdAsync(int id, CancellationToken cancellation);
    Task<JobApplicationDto> AddAsync(CreateJobApplicationDto createDto, CancellationToken cancellation);
    Task UpdateAsync(int id, UpdateJobApplicationDto updateDto, CancellationToken cancellation);
    Task<bool> DeleteAsync(int id, CancellationToken cancellation);
    Task<JobApplicationDto> SubmitApplicationWorkflowAsync(ApplicationWorkflowDto workflowDto, CancellationToken cancellation);
    Task UpdateStatusAsync(int id, UpdateApplicationStatusDto updateStatusDto, CancellationToken cancellation);
    Task UpdateFilesPathsAsync(int id, string? resumePath, string? coverLetterPath, CancellationToken cancellation);
}
