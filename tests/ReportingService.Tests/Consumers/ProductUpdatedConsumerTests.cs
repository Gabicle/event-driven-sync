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

public class ProductUpdatedConsumerTests : ReportingServiceTestBase
{
    private readonly ProductUpdatedConsumer _consumer;
    private readonly ILogger<ProductUpdatedConsumer> _logger;

    public ProductUpdatedConsumerTests()
    {
        _logger = Substitute.For<ILogger<ProductUpdatedConsumer>>();
        _consumer = new ProductUpdatedConsumer(Db, _logger);
    }

    [Fact]
    public async Task Consume_ValidMessage_RecordsChangeLog()
    {
        // Arrange
        var messageId = Guid.NewGuid();

        var message = new ProductUpdated
        {
            ProductId = Guid.NewGuid(),
            Name = "Premium Wireless Headphones",
            Description = "Noise cancelling over-ear headphones",
            Price = 199.99m,
            Category = "Electronics",
            UpdatedAt = DateTime.UtcNow
        };

        var context = Substitute.For<ConsumeContext<ProductUpdated>>();
        context.Message.Returns(message);
        context.MessageId.Returns(messageId);
        context.CancellationToken.Returns(CancellationToken.None);

        // Act
        await _consumer.Consume(context);

        // Assert
        var changeLog = await Db.ProductChangeLogs
            .FirstOrDefaultAsync(p => p.ProductId == message.ProductId);

        changeLog.Should().NotBeNull();
        changeLog!.Name.Should().Be("Premium Wireless Headphones");
        changeLog.Price.Should().Be(199.99m);
        changeLog.EventType.Should().Be("Updated");
    }

    [Fact]
    public async Task Consume_DuplicateMessage_SkipsRecording()
    {
        // Arrange
        var messageId = Guid.NewGuid();

        var existing = new ProductChangeLogBuilder()
            .WithMessageId(messageId)
            .WithEventType("Updated")
            .Build();

        await InsertChangeLogAsync(existing);

        var message = new ProductUpdated
        {
            ProductId = Guid.NewGuid(),
            Name = "Premium Wireless Headphones",
            Description = "Noise cancelling over-ear headphones",
            Price = 199.99m,
            Category = "Electronics",
            UpdatedAt = DateTime.UtcNow
        };

        var context = Substitute.For<ConsumeContext<ProductUpdated>>();
        context.Message.Returns(message);
        context.MessageId.Returns(messageId);
        context.CancellationToken.Returns(CancellationToken.None);

        // Act
        await _consumer.Consume(context);

        // Assert
        var count = Db.ProductChangeLogs.Count();
        count.Should().Be(1);
    }

    [Fact]
    public async Task Consume_ValidMessage_RecordsCorrectEventType()
    {
        // Arrange
        var messageId = Guid.NewGuid();

        var message = new ProductUpdated
        {
            ProductId = Guid.NewGuid(),
            Name = "Premium Wireless Headphones",
            Description = "Noise cancelling over-ear headphones",
            Price = 199.99m,
            Category = "Electronics",
            UpdatedAt = DateTime.UtcNow
        };

        var context = Substitute.For<ConsumeContext<ProductUpdated>>();
        context.Message.Returns(message);
        context.MessageId.Returns(messageId);
        context.CancellationToken.Returns(CancellationToken.None);

        // Act
        await _consumer.Consume(context);

        // Assert
        var changeLog = await Db.ProductChangeLogs
            .FirstOrDefaultAsync(p => p.ProductId == message.ProductId);

        changeLog.Should().NotBeNull();
        changeLog!.EventType.Should().Be("Updated");
    }
}
