namespace JobApplicationTracker.Api.Services.Interfaces;

public interface IFileStorageBackgroundService
{
    Task UploadApplicationFilesAsync(
        int applicationId,
        string companyName,
        string jobTitle,
        DateTime applicationDate, 
        IFormFile? resume,
        IFormFile? coverLetter,
        CancellationToken cancellationToken);
}
