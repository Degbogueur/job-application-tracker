namespace JobApplicationTracker.Api.Services.Interfaces;

public interface IFileStorageService
{
    Task<string> UploadFileAsync(IFormFile file, string directoryName, CancellationToken cancellationToken);

    bool DeleteFile(string filePath);

    Task<byte[]> DownloadFileAsync(string filePath, CancellationToken cancellationToken);
}