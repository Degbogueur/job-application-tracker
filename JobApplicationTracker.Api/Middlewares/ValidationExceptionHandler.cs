using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace JobApplicationTracker.Api.Middlewares;

public class ValidationExceptionHandler : IExceptionHandler
{
    private readonly ILogger<ValidationExceptionHandler> _logger;

    public ValidationExceptionHandler(ILogger<ValidationExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        if (exception is not ValidationException validationException)
        {
            return false;
        }

        httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;

        var errors = validationException.Errors.Select(e => e.ErrorMessage).ToArray();
        var problemDetails = new ProblemDetails
        {
            Type = nameof(ValidationException),
            Title = "Validation failed",
            Detail = "One or more validation errors occurred",
            Status = StatusCodes.Status400BadRequest
        };
        problemDetails.Extensions.Add("errors", errors);

        _logger.LogError(exception, "Validation failed for request {path}", httpContext.Request.Path);

        await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);
        return true;
    }
}
