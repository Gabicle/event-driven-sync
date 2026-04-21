using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using ProductService.Data;
using ProductService.Models;

namespace ProductService.Tests.Infrastructure;

/// <summary>
/// Base class for ProductService tests.
/// Provides a shared SQLite in-memory database and helper methods.
/// </summary>
public abstract class ProductServiceTestBase : IDisposable
{
    private readonly SqliteConnection _connection;
    protected readonly ProductDbContext Db;

    protected ProductServiceTestBase()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<ProductDbContext>()
            .UseSqlite(_connection)
            .Options;

        Db = new ProductDbContext(options);
        Db.Database.EnsureCreated();
    }


    protected async Task<Product> InsertProductAsync(Product product)
    {
        Db.Products.Add(product);
        await Db.SaveChangesAsync();
        return product;
    }

    public void Dispose()
    {
        Db.Dispose();
        _connection.Dispose();
    }
}
