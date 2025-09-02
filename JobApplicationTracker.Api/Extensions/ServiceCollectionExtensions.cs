using FluentValidation;
using Hangfire;
using Hangfire.PostgreSql;
using JobApplicationTracker.Api.Data;
using JobApplicationTracker.Api.Middlewares;
using JobApplicationTracker.Api.Services;
using JobApplicationTracker.Api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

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

    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<ICompanyService, CompanyService>();
        services.AddScoped<IJobOfferService, JobOfferService>();
        services.AddScoped<IJobApplicationService, JobApplicationService>();
        services.AddScoped<IFileStorageService, LocalFileStorageService>();
        services.AddScoped<IFileStorageBackgroundService, FileStorageBackgroundService>();
        return services;
    }

    public static IServiceCollection AddExceptionHandling(this IServiceCollection services)
    {
        services.AddExceptionHandler<ValidationExceptionHandler>();
        services.AddExceptionHandler<GlobalExceptionHandler>();
        services.AddProblemDetails();

        return services;
    }

    public static IServiceCollection AddFluentValidation(this IServiceCollection services)
    {
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
        return services;
    }

    public static IServiceCollection AddHangfireServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddHangfire(config =>
            config.UsePostgreSqlStorage(c =>
                c.UseNpgsqlConnection(configuration.GetConnectionString("DbConnectionString"))));
        services.AddHangfireServer();
        return services;
    }
}
