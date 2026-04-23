using Contracts;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using ReportingService.Data;
using ReportingService.Models;

namespace ReportingService.Consumers;

public partial class ProductCreatedConsumer : IConsumer<ProductCreated>
{
    private readonly ReportingDbContext _db;
    private readonly ILogger<ProductCreatedConsumer> _logger;

    public ProductCreatedConsumer(ReportingDbContext db, ILogger<ProductCreatedConsumer> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<ProductCreated> context)
    {
        var message = context.Message;
        var messageId = context.MessageId ?? NewId.NextGuid();

        await RecordChangeAsync(message, messageId, context.CancellationToken);
    }

    private async Task RecordChangeAsync(
        ProductCreated message,
        Guid messageId,
        CancellationToken cancellationToken)
    {
        var alreadyProcessed = await _db.ProductChangeLogs
            .AnyAsync(p => p.MessageId == messageId, cancellationToken);

        if (alreadyProcessed)
        {
            LogDuplicateSkipped(message.ProductId, messageId);
            return;
        }

        var changeLog = new ProductChangeLog
        {
            Id = NewId.NextGuid(),
            MessageId = messageId,
            ProductId = message.ProductId,
            EventType = "Created",
            Name = message.Name,
            Price = message.Price,
            Category = message.Category,
            OccurredAt = message.CreatedAt
        };

        _db.ProductChangeLogs.Add(changeLog);
        await _db.SaveChangesAsync(cancellationToken);

        LogChangeRecorded(message.ProductId, "Created");
    }

    [LoggerMessage(Level = LogLevel.Warning,
        Message = "Duplicate message {MessageId} for product {ProductId} : skipping")]
    partial void LogDuplicateSkipped(Guid productId, Guid messageId);

    [LoggerMessage(Level = LogLevel.Information,
        Message = "Recorded {EventType} change for product {ProductId}")]
    partial void LogChangeRecorded(Guid productId, string eventType);
}
