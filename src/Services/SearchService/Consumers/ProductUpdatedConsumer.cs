using Contracts;
using MassTransit;
using SearchService.Data;
using SearchService.Models;

namespace SearchService.Consumers;

public partial class ProductUpdatedConsumer : IConsumer<ProductUpdated>
{
    private readonly SearchDbContext _db;

    private readonly ILogger<ProductUpdatedConsumer> _logger;

    public ProductUpdatedConsumer(SearchDbContext db, ILogger<ProductUpdatedConsumer> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<ProductUpdated> context)
    {
        var message = context.Message;

        LogIndexingProduct(message.ProductId, message.Name);

        await IndexProductAsync(message, context.CancellationToken);

    }

    private async Task IndexProductAsync(ProductUpdated message, CancellationToken cancellationToken)
    {

        var existing = await _db.ProductIndex
           .FindAsync([message.ProductId], cancellationToken);

        if (existing is null)
        {
            LogNotFound(message.ProductId);
            return;
        }

        existing.Name = message.Name;
        existing.Description = message.Description;
        existing.Price = message.Price;
        existing.Category = message.Category;
        existing.LastIndexedAt = DateTime.UtcNow;



        await _db.SaveChangesAsync(cancellationToken);

        LogIndexedSuccessfully(message.ProductId);
    }



    [LoggerMessage(Level = LogLevel.Information, Message = "Indexing updated product {ProductId} : {Name}")]
    partial void LogIndexingProduct(Guid productId, string name);

    [LoggerMessage(Level = LogLevel.Warning, Message = "Product {ProductId} does not exist")]
    partial void LogNotFound(Guid productId);


    [LoggerMessage(Level = LogLevel.Information, Message = "Product {ProductId} indexed successfully")]
    partial void LogIndexedSuccessfully(Guid productId);
}
