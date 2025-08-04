using JobApplicationTracker.Api.Data;
using JobApplicationTracker.Api.Middlewares;
using JobApplicationTracker.Api.Services;
using JobApplicationTracker.Api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace JobApplicationTracker.Api.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddDbContext(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<JobTrackerDbContext>(opt =>
        {
            opt.UseNpgsql(configuration.GetConnectionString("DbConnectionString"));
        });
        return services;
    }

    public static IServiceCollection AddServices(this IServiceCollection services)
    {
        services.AddScoped<ICompanyService, CompanyService>();
        services.AddScoped<IJobOfferService, JobOfferService>();
        services.AddScoped<IJobApplicationService, JobApplicationService>();
        return services;
    }

    public static IServiceCollection AddExceptionHandling(this IServiceCollection services)
    {
        services.AddExceptionHandler<GlobalExceptionHandler>();
        services.AddProblemDetails();

        return services;
    }
}
