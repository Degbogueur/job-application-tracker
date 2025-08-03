using JobApplicationTracker.Api.Models.DTOs.JobApplication;

namespace JobApplicationTracker.Api.Services.Interfaces;

public interface IJobApplicationService
{
    Task<List<JobApplicationDto>> GetAllAsync();
    Task<List<JobApplicationDto>> GetAllByUserIdAsync(string userId);
    Task<JobApplicationDto?> GetByIdAsync(int id);
    Task<JobApplicationDto> AddAsync(CreateJobApplicationDto createDto);
    Task UpdateAsync(int id, UpdateJobApplicationDto updateDto);
    Task<bool> DeleteAsync(int id);
    Task<JobApplicationDto> SubmitApplicationWorkflowAsync(ApplicationWorkflowDto workflowDto);
    Task UpdateStatusAsync(int id, UpdateApplicationStatusDto updateStatusDto);
}
