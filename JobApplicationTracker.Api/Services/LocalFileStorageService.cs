using JobApplicationTracker.Api.Exceptions;
using JobApplicationTracker.Api.Services.Interfaces;

namespace JobApplicationTracker.Api.Services;

public class LocalFileStorageService : IFileStorageService
{
    private readonly ILogger<LocalFileStorageService> _logger;

    public LocalFileStorageService(ILogger<LocalFileStorageService> logger)
    {
        _logger = logger;
    }

    private static string GetUploadsFolder()
    {
        // TODO: Use JWT
        // string userId = await GetCurrentUserId();
        string userId = Guid.NewGuid().ToString();
        string uploadsFolderPath = Path.Combine(Directory.GetCurrentDirectory(), "Uploads", userId);

        if (!Directory.Exists(uploadsFolderPath))
        {
            Directory.CreateDirectory(uploadsFolderPath);
        }

        return uploadsFolderPath;
    }

    public async Task<string> UploadFileAsync(IFormFile file, string directoryName, CancellationToken cancellationToken = default)
    {
        var uploadsFolder = GetUploadsFolder();
        var applicationDirectory = Path.Combine(uploadsFolder, directoryName);
        if (!Directory.Exists(applicationDirectory))
        {
            Directory.CreateDirectory(applicationDirectory);
        }

        var filePath = Path.Combine(applicationDirectory, file.FileName);

        using var stream = File.Create(filePath);
        await file.CopyToAsync(stream, cancellationToken);

        var relativePath = Path.GetRelativePath(uploadsFolder, filePath);
        return relativePath;
    }

    public bool DeleteFile(string filePath)
    {
        try
        {
            var fullPath = Path.Combine(GetUploadsFolder(), filePath);
            
            if (!File.Exists(fullPath)) 
            { 
                _logger.LogWarning("File not found: {FilePath}", fullPath);
                return false;
            }

            File.Delete(fullPath);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to delete file: {FilePath}", filePath);
            return false;
        }
    }

    public async Task<byte[]> DownloadFileAsync(string filePath, CancellationToken cancellationToken = default)
    {
        var fullPath = Path.Combine(GetUploadsFolder(), filePath);

        if (!File.Exists(fullPath))
            throw new NotFoundException(fullPath);

        return await File.ReadAllBytesAsync(fullPath, cancellationToken);
    }
}
