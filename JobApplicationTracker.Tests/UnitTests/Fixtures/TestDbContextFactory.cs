using JobApplicationTracker.Api.Data;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace JobApplicationTracker.Tests.UnitTests.Fixtures;

public class TestDbContextFactory : IDisposable
{
    private readonly SqliteConnection _connection;
    public TestDbContextFactory()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();
    }

    public JobTrackerDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<JobTrackerDbContext>()
            .UseSqlite(_connection)
            .Options;

        var context = new JobTrackerDbContext(options);
        context.Database.EnsureCreated();
        return context;
    }

    public void Dispose()
    {
        _connection.Dispose();
    }
}
