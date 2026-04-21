using FluentValidation;
using FluentAssertions;
using MassTransit;
using NSubstitute;
using Contracts;
using ProductService.Features.UpdateProduct;
using ProductService.Tests.Infrastructure;
using ProductService.Tests.Builders;

namespace ProductService.Tests.Features.UpdateProduct;


public class UpdateProductHandlerTests : ProductServiceTestBase
{
    private readonly IPublishEndpoint _publishEndpoint;
    private readonly IValidator<UpdateProductRequest> _validator;
    private readonly UpdateProductHandler _handler;

    public UpdateProductHandlerTests()
    {
        _publishEndpoint = Substitute.For<IPublishEndpoint>();
        _validator = new UpdateProductValidator();
        _handler = new UpdateProductHandler(Db, _publishEndpoint, _validator);

    }
    [Fact]
    public async Task HandleAsync_ValidRequest_ReturnsSuccess()
    {
        // Arrange
        var product = new ProductBuilder()
            .Build();

        await InsertProductAsync(product);

        var request = new UpdateProductRequest(
            Name: "Premium Wireless Headphones",
            Description: product.Description,
            Price: product.Price,
            Category: product.Category
        );

        // Act
        var result = await _handler.HandleAsync(product.Id, request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.ProductId.Should().NotBeEmpty();
        result.Value.Name.Should().Be("Premium Wireless Headphones");
        result.Value.Price.Should().Be(149.99m);
        result.Value.Category.Should().Be("Electronics");
    }


    [Fact]
    public async Task HandleAsync_ValidRequest_SavesUpdatedProductToDatabase()
    {

        // Arrange
        var product = new ProductBuilder()
            .Build();

        await InsertProductAsync(product);

        var request = new UpdateProductRequest(
            Name: "Premium Wireless Headphones",
            Description: product.Description,
            Price: product.Price,
            Category: product.Category
        );

        // Act
        var result = await _handler.HandleAsync(product.Id, request, CancellationToken.None);

        //Assert
        var savedProduct = await Db.Products.FindAsync(result.Value!.ProductId);
        savedProduct.Should().NotBeNull();
        savedProduct!.Name.Should().Be("Premium Wireless Headphones");
        savedProduct.Price.Should().Be(149.99m);
    }


    [Fact]
    public async Task HandleAsync_ValidRequest_PublishesProductUpdatedEvent()
    {
        // Arrange
        var product = new ProductBuilder()
            .Build();

        await InsertProductAsync(product);

        var request = new UpdateProductRequest(
            Name: "Premium Wireless Headphones",
            Description: product.Description,
            Price: product.Price,
            Category: product.Category
        );

        // Act
        var result = await _handler.HandleAsync(product.Id, request, CancellationToken.None);

        // Assert
        await _publishEndpoint.Received(1).Publish(
            Arg.Is<ProductUpdated>(e =>
                e.Name == "Premium Wireless Headphones" &&
                e.Price == 149.99m),
            Arg.Any<CancellationToken>()
        );

    }

    [Fact]
    public async Task HandleAsync_ProductNotFound_ReturnsNotFoundFailure()
    {
        //Arrange
        var product = new ProductBuilder().Build();

        var request = new UpdateProductRequest(
            Name: "Premium Wireless Headphones",
            Description: product.Description,
            Price: product.Price,
            Category: product.Category
        );


        //Act
        var result = await _handler.HandleAsync(product.Id, request, CancellationToken.None);


        //Assert
        result.IsFailure.Should().BeTrue();
        result.ErrorType.Should().Be(ResultErrorType.NotFound);
    }

    [Fact]
    public async Task HandleAsync_EmptyName_ReturnsValidationFailure()
    {
        // Arrange
        var product = new ProductBuilder()
            .Build();

        await InsertProductAsync(product);

        var request = new UpdateProductRequest(
            Name: string.Empty,
            Description: product.Description,
            Price: product.Price,
            Category: product.Category
        );

        // Act
        var result = await _handler.HandleAsync(product.Id, request, CancellationToken.None);

        //Assert
        result.IsFailure.Should().BeTrue();
        result.ErrorType.Should().Be(ResultErrorType.Validation);
        result.Error.Should().Contain("Product name is required");

    }


    [Fact]
    public async Task HandleAsync_NegativePrice_ReturnsValidationFailure()
    {
        // Arrange
        var product = new ProductBuilder()
            .Build();

        await InsertProductAsync(product);

        var request = new UpdateProductRequest(
            Name: "Premium Wireless Headphones",
            Description: product.Description,
            Price: -40m,
            Category: product.Category
        );

        // Act
        var result = await _handler.HandleAsync(product.Id, request, CancellationToken.None);

        //Assert
        result.IsFailure.Should().BeTrue();
        result.ErrorType.Should().Be(ResultErrorType.Validation);
        result.Error.Should().Contain("Price must be greater than zero");

    }


    [Fact]
    public async Task HandleAsync_ProductNotFound_DoesNotPublishEvent()
    {
        //Arrange
        var product = new ProductBuilder().Build();

        var request = new UpdateProductRequest(
            Name: "Premium Wireless Headphones",
            Description: product.Description,
            Price: product.Price,
            Category: product.Category
        );


        //Act
        await _handler.HandleAsync(product.Id, request, CancellationToken.None);


        //Assert
        await _publishEndpoint.DidNotReceive().Publish(Arg.Any<ProductUpdated>(),
        Arg.Any<CancellationToken>());
    }


}
