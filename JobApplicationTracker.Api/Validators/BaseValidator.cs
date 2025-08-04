using FluentValidation;

namespace JobApplicationTracker.Api.Validators;

public abstract class BaseValidator<T> : AbstractValidator<T>
{
    protected bool BeAValidUrl(string? url)
    {
        return Uri.TryCreate(url, UriKind.Absolute, out var uri) &&
            (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
    }
}
