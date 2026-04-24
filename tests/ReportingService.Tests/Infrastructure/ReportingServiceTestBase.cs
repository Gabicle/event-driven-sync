using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using ReportingService.Data;
using ReportingService.Models;

namespace ReportingService.Tests.Infrastructure;

public abstract class ReportingServiceTestBase : IDisposable
{
    private readonly SqliteConnection _connection;
    protected readonly ReportingDbContext Db;

    protected ReportingServiceTestBase()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<ReportingDbContext>()
            .UseSqlite(_connection)
            .Options;

        Db = new ReportingDbContext(options);
        Db.Database.EnsureCreated();
    }

    protected async Task<ProductChangeLog> InsertChangeLogAsync(ProductChangeLog changeLog)
    {
        Db.ProductChangeLogs.Add(changeLog);
        await Db.SaveChangesAsync();
        return changeLog;
    }

    public void Dispose()
    {
        Db.Dispose();
        _connection.Dispose();
    }
}
