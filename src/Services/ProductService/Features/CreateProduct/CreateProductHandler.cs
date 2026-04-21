using Contracts;
using FluentValidation;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using ProductService.Data;
using ProductService.Models;

namespace ProductService.Features.CreateProduct;

public class CreateProductHandler
{
    private const string _persistenceErrorMessage = "An error occurred while creating the product.";

    private readonly ProductDbContext _db;
    private readonly IPublishEndpoint _publishEndpoint;
    private readonly IValidator<CreateProductRequest> _validator;

    public CreateProductHandler(
        ProductDbContext db,
        IPublishEndpoint publishEndpoint,
        IValidator<CreateProductRequest> validator)
    {
        _db = db;
        _publishEndpoint = publishEndpoint;
        _validator = validator;
    }


    public async Task<Result<CreateProductResponse>> HandleAsync(
        CreateProductRequest request,
        CancellationToken cancellationToken = default)
    {
        var validationResult = await _validator.ValidateAsync(request, cancellationToken);

        if (!validationResult.IsValid)
        {
            string errors = string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage));
            return Result<CreateProductResponse>.Failure(errors, ResultErrorType.Validation);
        }

        return await CreateProductAsync(request, cancellationToken);
    }

    private async Task<Result<CreateProductResponse>> CreateProductAsync(
        CreateProductRequest request,
        CancellationToken cancellationToken)
    {
        await using IDbContextTransaction transaction = await _db.Database
            .BeginTransactionAsync(cancellationToken);

        try
        {
            Product product = BuildProduct(request);

            _db.Products.Add(product);

            await PublishProductCreatedEventAsync(product, cancellationToken);

            await _db.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return Result<CreateProductResponse>.Success(MapToResponse(product));
        }
        catch (DbUpdateException)
        {
            await transaction.RollbackAsync(cancellationToken);
            return Result<CreateProductResponse>.Failure(
                _persistenceErrorMessage,
                ResultErrorType.Persistence
            );
        }
        catch (Exception)
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    private static Product BuildProduct(CreateProductRequest request) =>
        new()
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Description = request.Description,
            Price = request.Price,
            Category = request.Category,
            CreatedAt = DateTime.UtcNow
        };

    private async Task PublishProductCreatedEventAsync(
        Product product,
        CancellationToken cancellationToken) =>
        await _publishEndpoint.Publish(
            new ProductCreated
            {
                ProductId = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                Category = product.Category,
                CreatedAt = product.CreatedAt
            },
            cancellationToken
        );

    private static CreateProductResponse MapToResponse(Product product) =>
        new(
            product.Id,
            product.Name,
            product.Price,
            product.Category,
            product.CreatedAt
        );
}
