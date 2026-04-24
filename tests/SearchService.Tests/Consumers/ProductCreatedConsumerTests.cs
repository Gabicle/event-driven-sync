using Contracts;
using FluentAssertions;
using MassTransit;
using Microsoft.Extensions.Logging;
using NSubstitute;
using SearchService.Consumers;
using SearchService.Tests.Builders;
using SearchService.Tests.Infrastructure;

namespace SearchService.Tests.Consumers;

public class ProductCreatedConsumerTests : SearchServiceTestBase
{
    private readonly ILogger<ProductCreatedConsumer> _logger;
    private readonly ProductCreatedConsumer _consumer;

    public ProductCreatedConsumerTests()
    {
        _logger = Substitute.For<ILogger<ProductCreatedConsumer>>();
        _consumer = new ProductCreatedConsumer(Db, _logger);
    }

    [Fact]
    public async Task Consume_ValidMessage_IndexesProduct()
    {
        // Arrange
        var message = new ProductCreated
        {
            ProductId = Guid.NewGuid(),
            Name = "Wireless Headphones",
            Description = "Noise cancelling over-ear headphones",
            Price = 149.99m,
            Category = "Electronics",
            CreatedAt = DateTime.UtcNow
        };

        var context = Substitute.For<ConsumeContext<ProductCreated>>();
        context.Message.Returns(message);
        context.CancellationToken.Returns(CancellationToken.None);

        // Act
        await _consumer.Consume(context);

        // Assert
        var indexed = await Db.ProductIndex.FindAsync(message.ProductId);
        indexed.Should().NotBeNull();
        indexed!.Name.Should().Be("Wireless Headphones");
        indexed.Price.Should().Be(149.99m);
        indexed.Category.Should().Be("Electronics");
    }

    [Fact]
    public async Task Consume_DuplicateMessage_SkipsIndexing()
    {
        // Arrange
        var productId = Guid.NewGuid();

        var existingProduct = new ProductIndexBuilder()
            .WithId(productId)
            .WithName("Wireless Headphones")
            .Build();

        await InsertProductIndexAsync(existingProduct);

        var message = new ProductCreated
        {
            ProductId = productId,
            Name = "Wireless Headphones",
            Description = "Noise cancelling over-ear headphones",
            Price = 149.99m,
            Category = "Electronics",
            CreatedAt = DateTime.UtcNow
        };

        var context = Substitute.For<ConsumeContext<ProductCreated>>();
        context.Message.Returns(message);
        context.CancellationToken.Returns(CancellationToken.None);

        // Act
        await _consumer.Consume(context);

        // Assert
        var count = Db.ProductIndex.Count(p => p.Id == productId);
        count.Should().Be(1);
    }

    [Fact]
    public async Task Consume_DuplicateMessage_DoesNotCreateDuplicateEntry()
    {
        // Arrange
        var productId = Guid.NewGuid();

        var existingProduct = new ProductIndexBuilder()
            .WithId(productId)
            .WithName("Wireless Headphones")
            .Build();

        await InsertProductIndexAsync(existingProduct);

        var message = new ProductCreated
        {
            ProductId = productId,
            Name = "Wireless Headphones",
            Description = "Noise cancelling over-ear headphones",
            Price = 149.99m,
            Category = "Electronics",
            CreatedAt = DateTime.UtcNow
        };

        var context = Substitute.For<ConsumeContext<ProductCreated>>();
        context.Message.Returns(message);
        context.CancellationToken.Returns(CancellationToken.None);

        // Act
        await _consumer.Consume(context);
        await _consumer.Consume(context);

        // Assert
        var totalCount = Db.ProductIndex.Count();
        totalCount.Should().Be(1);
    }
}
