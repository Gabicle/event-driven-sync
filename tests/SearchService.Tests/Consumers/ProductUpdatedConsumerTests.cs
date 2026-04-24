using Contracts;
using FluentAssertions;
using MassTransit;
using Microsoft.Extensions.Logging;
using NSubstitute;
using SearchService.Consumers;
using SearchService.Tests.Builders;
using SearchService.Tests.Infrastructure;

namespace SearchService.Tests.Consumers;


public class ProductUpdatedConsumerTests : SearchServiceTestBase
{

    private readonly ProductUpdatedConsumer _consumer;
    private readonly ILogger<ProductUpdatedConsumer> _logger;

    public ProductUpdatedConsumerTests()
    {
        _logger = Substitute.For<ILogger<ProductUpdatedConsumer>>();
        _consumer = new ProductUpdatedConsumer(Db, _logger);
    }



    [Fact]
    public async Task Consume_ValidMessage_UpdatesProductInIndex()
    {
        //Arrange
        var productId = Guid.NewGuid();
        var existingProduct = new ProductIndexBuilder()
           .WithId(productId)
           .WithName("Wireless Headphones")
           .Build();

        await InsertProductIndexAsync(existingProduct);

        var message = new ProductUpdated
        {
            ProductId = productId,
            Name = "Premium Wireless Headphones",
            Description = existingProduct.Description,
            Price = existingProduct.Price,
            Category = existingProduct.Category,
            UpdatedAt = DateTime.UtcNow
        };
        var context = Substitute.For<ConsumeContext<ProductUpdated>>();
        context.Message.Returns(message);
        context.CancellationToken.Returns(CancellationToken.None);

        // Act
        await _consumer.Consume(context);

        //Assert
        var indexed = await Db.ProductIndex.FindAsync(message.ProductId);
        indexed.Should().NotBeNull();
        indexed!.Name.Should().Be("Premium Wireless Headphones");

    }
    // Consume_ProductNotFound_SkipsUpdate

    [Fact]
    public async Task Consume_ProductNotFound_SkipsUpdate()
    {
        //Arrange
        var productId = Guid.NewGuid();
        var productThatDoesNotExist = new ProductIndexBuilder()
           .WithId(productId)
           .Build();


        var message = new ProductUpdated
        {
            ProductId = productId,
            Name = "Premium Wireless Headphones",
            Description = productThatDoesNotExist.Description,
            Price = productThatDoesNotExist.Price,
            Category = productThatDoesNotExist.Category,
            UpdatedAt = DateTime.UtcNow
        };
        var context = Substitute.For<ConsumeContext<ProductUpdated>>();
        context.Message.Returns(message);
        context.CancellationToken.Returns(CancellationToken.None);

        // Act
        await _consumer.Consume(context);

        //Assert
        var count = Db.ProductIndex.Count(p => p.Id == productId);
        count.Should().Be(0);

    }



    [Fact]
    public async Task Consume_ValidMessage_DoesNotCreateDuplicateEntry()
    {
        //Arrange
        var productId = Guid.NewGuid();
        var existingProduct = new ProductIndexBuilder()
           .WithId(productId)
           .Build();

        await InsertProductIndexAsync(existingProduct);
        var message = new ProductUpdated
        {
            ProductId = productId,
            Name = "Premium Wireless Headphones",
            Description = existingProduct.Description,
            Price = existingProduct.Price,
            Category = existingProduct.Category,
            UpdatedAt = DateTime.UtcNow
        };
        var context = Substitute.For<ConsumeContext<ProductUpdated>>();
        context.Message.Returns(message);
        context.CancellationToken.Returns(CancellationToken.None);

        // Act
        await _consumer.Consume(context);
        await _consumer.Consume(context);


        //Assert
        var count = Db.ProductIndex.Count();
        count.Should().Be(1);

    }

}
