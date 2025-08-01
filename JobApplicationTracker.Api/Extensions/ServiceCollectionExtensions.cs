using JobApplicationTracker.Api.Data;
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
}
