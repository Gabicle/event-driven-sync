using Contracts;
using FluentAssertions;
using FluentValidation;
using MassTransit;
using NSubstitute;
using ProductService.Features.CreateProduct;
using ProductService.Tests.Infrastructure;

namespace ProductService.Tests.Features.CreateProduct;

public class CreateProductHandlerTests : ProductServiceTestBase
{
    private readonly IPublishEndpoint _publishEndpoint;
    private readonly IValidator<CreateProductRequest> _validator;
    private readonly CreateProductHandler _handler;

    public CreateProductHandlerTests()
    {
        _publishEndpoint = Substitute.For<IPublishEndpoint>();
        _validator = new CreateProductValidator();
        _handler = new CreateProductHandler(Db, _publishEndpoint, _validator);
    }

    [Fact]
    public async Task HandleAsync_ValidRequest_ReturnsSuccess()
    {
        // Arrange
        var request = new CreateProductRequest(
            Name: "Wireless Headphones",
            Description: "Noise cancelling over-ear headphones",
            Price: 149.99m,
            Category: "Electronics"
        );

        // Act
        var result = await _handler.HandleAsync(request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.ProductId.Should().NotBeEmpty();
        result.Value.Name.Should().Be("Wireless Headphones");
        result.Value.Price.Should().Be(149.99m);
        result.Value.Category.Should().Be("Electronics");
    }

    [Fact]
    public async Task HandleAsync_ValidRequest_SavesProductToDatabase()
    {
        // Arrange
        var request = new CreateProductRequest(
            Name: "Wireless Headphones",
            Description: "Noise cancelling over-ear headphones",
            Price: 149.99m,
            Category: "Electronics"
        );

        // Act
        var result = await _handler.HandleAsync(request, CancellationToken.None);

        // Assert
        var savedProduct = await Db.Products.FindAsync(result.Value!.ProductId);
        savedProduct.Should().NotBeNull();
        savedProduct!.Name.Should().Be("Wireless Headphones");
        savedProduct.Price.Should().Be(149.99m);
    }

    [Fact]
    public async Task HandleAsync_ValidRequest_PublishesProductCreatedEvent()
    {
        // Arrange
        var request = new CreateProductRequest(
            Name: "Wireless Headphones",
            Description: "Noise cancelling over-ear headphones",
            Price: 149.99m,
            Category: "Electronics"
        );

        // Act
        await _handler.HandleAsync(request, CancellationToken.None);

        // Assert
        await _publishEndpoint.Received(1).Publish(
            Arg.Is<ProductCreated>(e =>
                e.Name == "Wireless Headphones" &&
                e.Price == 149.99m),
            Arg.Any<CancellationToken>()
        );
    }

    [Fact]
    public async Task HandleAsync_EmptyName_ReturnsValidationFailure()
    {
        // Arrange
        var request = new CreateProductRequest(
            Name: string.Empty,
            Description: "Some description",
            Price: 49.99m,
            Category: "Electronics"
        );

        // Act
        var result = await _handler.HandleAsync(request, CancellationToken.None);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.ErrorType.Should().Be(ResultErrorType.Validation);
        result.Error.Should().Contain("Product name is required");
    }

    [Fact]
    public async Task HandleAsync_NegativePrice_ReturnsValidationFailure()
    {
        // Arrange
        var request = new CreateProductRequest(
            Name: "Wireless Headphones",
            Description: "Some description",
            Price: -10m,
            Category: "Electronics"
        );

        // Act
        var result = await _handler.HandleAsync(request, CancellationToken.None);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.ErrorType.Should().Be(ResultErrorType.Validation);
        result.Error.Should().Contain("Price must be greater than zero");
    }

    [Fact]
    public async Task HandleAsync_EmptyCategory_ReturnsValidationFailure()
    {
        // Arrange
        var request = new CreateProductRequest(
            Name: "Wireless Headphones",
            Description: "Some description",
            Price: 49.99m,
            Category: string.Empty
        );

        // Act
        var result = await _handler.HandleAsync(request, CancellationToken.None);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.ErrorType.Should().Be(ResultErrorType.Validation);
        result.Error.Should().Contain("Category is required");
    }

    [Fact]
    public async Task HandleAsync_EmptyName_DoesNotPublishEvent()
    {
        // Arrange
        var request = new CreateProductRequest(
            Name: string.Empty,
            Description: "Some description",
            Price: 49.99m,
            Category: "Electronics"
        );

        // Act
        await _handler.HandleAsync(request, CancellationToken.None);

        // Assert
        await _publishEndpoint.DidNotReceive().Publish(
            Arg.Any<ProductCreated>(),
            Arg.Any<CancellationToken>()
        );
    }
}
