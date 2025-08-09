using JobApplicationTracker.Api.Helpers;
using JobApplicationTracker.Api.Services.Interfaces;

namespace JobApplicationTracker.Api.Services;

public class FileStorageBackgroundService : IFileStorageBackgroundService
{
	private readonly IFileStorageService _fileStorageService;
	private readonly ILogger<FileStorageBackgroundService> _logger;
	private readonly IJobApplicationService _jobApplicationService;

    public FileStorageBackgroundService(
		IFileStorageService fileStorageService,
		ILogger<FileStorageBackgroundService> logger, 
		IJobApplicationService jobApplicationService)
    {
        _fileStorageService = fileStorageService;
        _logger = logger;
       _jobApplicationService = jobApplicationService;
    }

    public async Task UploadApplicationFilesAsync(
		int applicationId,
		string companyName,
		string jobTitle,
		DateTime applicationDate,
		IFormFile? resume,
		IFormFile? coverLetter,
		CancellationToken cancellationToken = default)
    {
        var directoryName = FileHelpers.GetApplicationDirectory(companyName, jobTitle, applicationDate);

		try
		{
			string? resumePath = null;
			string? coverLetterPath = null;

			if (resume != null)
				resumePath = await _fileStorageService.UploadFileAsync(resume, directoryName, cancellationToken);

			if (coverLetter != null)
				coverLetterPath = await _fileStorageService.UploadFileAsync(coverLetter, directoryName, cancellationToken);

			await _jobApplicationService.UpdateFilesPathsAsync(applicationId, resumePath, coverLetterPath, cancellationToken);
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, "Application for {JobTitle} at {CompanyName} files uploading failed", jobTitle, companyName);

			if (resume != null)
				_fileStorageService.DeleteFile(Path.Combine(directoryName, resume.FileName));
			if (coverLetter != null)
				_fileStorageService.DeleteFile(Path.Combine(directoryName, coverLetter.FileName));
			
			throw;
		}
    }
}
