using Contracts;
using MassTransit;
using SearchService.Data;
using SearchService.Models;

namespace SearchService.Consumers;


public partial class ProductCreatedConsumer : IConsumer<ProductCreated>
{
    private readonly SearchDbContext _db;
    private readonly ILogger<ProductCreatedConsumer> _logger;

    public ProductCreatedConsumer(SearchDbContext db, ILogger<ProductCreatedConsumer> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<ProductCreated> context)
    {
        var message = context.Message;

        LogIndexingProduct(message.ProductId, message.Name);

        await IndexProductAsync(message, context.CancellationToken);
    }

    private async Task IndexProductAsync(
        ProductCreated message,
        CancellationToken cancellationToken)
    {
        var existing = await _db.ProductIndex
            .FindAsync([message.ProductId], cancellationToken);

        if (existing is not null)
        {
            LogDuplicateSkipped(message.ProductId);
            return;
        }

        var productIndex = new ProductIndex
        {
            Id = message.ProductId,
            Name = message.Name,
            Description = message.Description,
            Price = message.Price,
            Category = message.Category,
            LastIndexedAt = DateTime.UtcNow
        };

        _db.ProductIndex.Add(productIndex);
        await _db.SaveChangesAsync(cancellationToken);

        LogIndexedSuccessfully(message.ProductId);
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "Indexing new product {ProductId} : {Name}")]
    partial void LogIndexingProduct(Guid productId, string name);

    [LoggerMessage(Level = LogLevel.Warning, Message = "Product {ProductId} already indexed : skipping duplicate")]
    partial void LogDuplicateSkipped(Guid productId);

    [LoggerMessage(Level = LogLevel.Information, Message = "Product {ProductId} indexed successfully")]
    partial void LogIndexedSuccessfully(Guid productId);
}
