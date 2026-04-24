using Contracts;
using FluentAssertions;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using NSubstitute;
using ReportingService.Consumers;
using ReportingService.Tests.Builders;
using ReportingService.Tests.Infrastructure;

namespace ReportingService.Tests.Consumers;

public class ProductCreatedConsumerTests : ReportingServiceTestBase
{
    private readonly ProductCreatedConsumer _consumer;
    private readonly ILogger<ProductCreatedConsumer> _logger;

    public ProductCreatedConsumerTests()
    {
        _logger = Substitute.For<ILogger<ProductCreatedConsumer>>();
        _consumer = new ProductCreatedConsumer(Db, _logger);
    }

    [Fact]
    public async Task Consume_ValidMessage_RecordsChangeLog()
    {
        // Arrange
        var messageId = Guid.NewGuid();

        var message = new ProductCreated
        {
            ProductId   = Guid.NewGuid(),
            Name        = "Wireless Headphones",
            Description = "Noise cancelling over-ear headphones",
            Price       = 149.99m,
            Category    = "Electronics",
            CreatedAt   = DateTime.UtcNow
        };

        var context = Substitute.For<ConsumeContext<ProductCreated>>();
        context.Message.Returns(message);
        context.MessageId.Returns(messageId);
        context.CancellationToken.Returns(CancellationToken.None);

        // Act
        await _consumer.Consume(context);

        // Assert
        var changeLog = await Db.ProductChangeLogs
            .FirstOrDefaultAsync(p => p.ProductId == message.ProductId);

        changeLog.Should().NotBeNull();
        changeLog!.Name.Should().Be("Wireless Headphones");
        changeLog.Price.Should().Be(149.99m);
        changeLog.EventType.Should().Be("Created");
    }

    [Fact]
    public async Task Consume_DuplicateMessage_SkipsRecording()
    {
        // Arrange
        var messageId = Guid.NewGuid();


        var existing = new ProductChangeLogBuilder()
            .WithMessageId(messageId)
            .Build();

        await InsertChangeLogAsync(existing);

        var message = new ProductCreated
        {
            ProductId   = Guid.NewGuid(),
            Name        = "Wireless Headphones",
            Description = "Noise cancelling over-ear headphones",
            Price       = 149.99m,
            Category    = "Electronics",
            CreatedAt   = DateTime.UtcNow
        };

        var context = Substitute.For<ConsumeContext<ProductCreated>>();
        context.Message.Returns(message);
        context.MessageId.Returns(messageId);
        context.CancellationToken.Returns(CancellationToken.None);

        // Act
        await _consumer.Consume(context);

        // Assert: still only the original entry, duplicate was skipped
        var count = Db.ProductChangeLogs.Count();
        count.Should().Be(1);
    }

    [Fact]
    public async Task Consume_ValidMessage_RecordsCorrectEventType()
    {
        // Arrange
        var messageId = Guid.NewGuid();

        var message = new ProductCreated
        {
            ProductId   = Guid.NewGuid(),
            Name        = "Wireless Headphones",
            Description = "Noise cancelling over-ear headphones",
            Price       = 149.99m,
            Category    = "Electronics",
            CreatedAt   = DateTime.UtcNow
        };

        var context = Substitute.For<ConsumeContext<ProductCreated>>();
        context.Message.Returns(message);
        context.MessageId.Returns(messageId);
        context.CancellationToken.Returns(CancellationToken.None);

        // Act
        await _consumer.Consume(context);

        // Assert: event type must be "Created" not "Updated"
        var changeLog = await Db.ProductChangeLogs
            .FirstOrDefaultAsync(p => p.ProductId == message.ProductId);

        changeLog.Should().NotBeNull();
        changeLog!.EventType.Should().Be("Created");
    }
}
