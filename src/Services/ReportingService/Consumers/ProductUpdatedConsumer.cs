using Contracts;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using ReportingService.Data;
using ReportingService.Models;

namespace ReportingService.Consumers;



public partial class ProductUpdatedConsumer : IConsumer<ProductUpdated>
{
    private readonly ReportingDbContext _db;

    private readonly ILogger<ProductUpdatedConsumer> _logger;

    public ProductUpdatedConsumer(ReportingDbContext db,
    ILogger<ProductUpdatedConsumer> logger
    )
    {
        _db = db;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<ProductUpdated> context)
    {

        var message = context.Message;
        var messageId = context.MessageId ?? NewId.NextGuid();

        await RecordChangeAsync(message, messageId, context.CancellationToken);


    }

    private async Task RecordChangeAsync(ProductUpdated message, Guid messageId, CancellationToken cancellationToken)
    {


        var isAlreadyProcessed = await _db.ProductChangeLogs.AnyAsync(p => p.MessageId == messageId, cancellationToken);

        if (isAlreadyProcessed)
        {
            LogDuplicateSkipped(message.ProductId, messageId);
            return;
        }

        var changeLog = new ProductChangeLog
        {
            Id = NewId.NextGuid(),
            MessageId = messageId,
            ProductId = message.ProductId,
            EventType = "Updated",
            Name = message.Name,
            Price = message.Price,
            Category = message.Category,
            OccurredAt = message.UpdatedAt
        };

        _db.ProductChangeLogs.Add(changeLog);
        await _db.SaveChangesAsync(cancellationToken);

        LogChangeRecorded(message.ProductId, "Updated");

    }

    [LoggerMessage(Level = LogLevel.Warning,
        Message = "Duplicate message {MessageId} for product {ProductId} : skipping")]
    partial void LogDuplicateSkipped(Guid productId, Guid messageId);

    [LoggerMessage(Level = LogLevel.Information,
       Message = "Recorded {EventType} change for product {ProductId}")]
    partial void LogChangeRecorded(Guid productId, string eventType);
}
