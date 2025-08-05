using FluentValidation;

namespace JobApplicationTracker.Api.Validators;

public abstract class BaseValidator<T> : AbstractValidator<T>
{
    protected bool BeAValidUrl(string? url)
    {
        return Uri.TryCreate(url, UriKind.Absolute, out var uri) &&
            (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
    }

    protected bool HaveAllowedExtension(IFormFile? file)
    {
        if (file == null) return false;

        var allowedExtensions = new[] { ".doc", ".docx", ".pdf" };
        var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();
        return allowedExtensions.Contains(fileExtension);
    }

    protected bool NotExceedMaxSize(IFormFile? file, long maxSize = 5 * 1024 * 1024)
    {
        if (file == null) return false;

        return file.Length <= maxSize;
    }
}
