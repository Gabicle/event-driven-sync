using Contracts;
using FluentValidation;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using ProductService.Data;
using ProductService.Models;

namespace ProductService.Features.UpdateProduct;


public class UpdateProductHandler
{
    private const string _persistenceErrorMessage = "An error occurred while updating the product.";

    private readonly ProductDbContext _db;
    private readonly IPublishEndpoint _publishEndpoint;
    private readonly IValidator<UpdateProductRequest> _validator;

    public UpdateProductHandler(
        ProductDbContext db,
        IPublishEndpoint publishEndpoint,
        IValidator<UpdateProductRequest> validator)
    {
        _db = db;
        _publishEndpoint = publishEndpoint;
        _validator = validator;
    }

    public async Task<Result<UpdateProductResponse>> HandleAsync(
        Guid productId,
        UpdateProductRequest request,
        CancellationToken cancellationToken = default)
    {
        var validationResult = await _validator.ValidateAsync(request, cancellationToken);

        if (!validationResult.IsValid)
        {
            string errors = string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage));
            return Result<UpdateProductResponse>.Failure(errors, ResultErrorType.Validation);
        }

        return await UpdateProductAsync(productId, request, cancellationToken);
    }

    private async Task<Result<UpdateProductResponse>> UpdateProductAsync(
        Guid productId,
        UpdateProductRequest request,
        CancellationToken cancellationToken)
    {
        await using IDbContextTransaction transaction = await _db.Database
            .BeginTransactionAsync(cancellationToken);

        try
        {
            Product? product = await _db.Products.FindAsync(
                [productId],
                cancellationToken
            );

            if (product is null)
            {
                return Result<UpdateProductResponse>.Failure(
                    $"Product {productId} was not found.",
                    ResultErrorType.NotFound
                );
            }

            ApplyChanges(product, request);

            await PublishProductUpdatedEventAsync(product, cancellationToken);

            await _db.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return Result<UpdateProductResponse>.Success(MapToResponse(product));
        }
        catch (DbUpdateException)
        {
            await transaction.RollbackAsync(cancellationToken);
            return Result<UpdateProductResponse>.Failure(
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

    private static void ApplyChanges(Product product, UpdateProductRequest request)
    {
        product.Name = request.Name;
        product.Description = request.Description;
        product.Price = request.Price;
        product.Category = request.Category;
        product.UpdatedAt = DateTime.UtcNow;
    }

    private async Task PublishProductUpdatedEventAsync(
        Product product,
        CancellationToken cancellationToken) =>
        await _publishEndpoint.Publish(
            new ProductUpdated
            {
                ProductId = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                Category = product.Category,
                UpdatedAt = product.UpdatedAt!.Value
            },
            cancellationToken
        );

    private static UpdateProductResponse MapToResponse(Product product) =>
        new(
            product.Id,
            product.Name,
            product.Price,
            product.Category,
            product.UpdatedAt!.Value
        );
}
