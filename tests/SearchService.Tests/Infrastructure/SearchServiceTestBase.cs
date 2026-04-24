using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using SearchService.Data;
using SearchService.Models;

namespace SearchService.Tests.Infrastructure;


public abstract class SearchServiceTestBase : IDisposable
{
    private readonly SqliteConnection _connection;
    protected readonly SearchDbContext Db;

    protected SearchServiceTestBase()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<SearchDbContext>()
            .UseSqlite(_connection)
            .Options;

        Db = new SearchDbContext(options);
        Db.Database.EnsureCreated();
    }

    protected async Task<ProductIndex> InsertProductIndexAsync(ProductIndex productIndex)
    {
        Db.ProductIndex.Add(productIndex);
        await Db.SaveChangesAsync();
        return productIndex;
    }

    public void Dispose()
    {
        Db.Dispose();
        _connection.Dispose();
    }
}
