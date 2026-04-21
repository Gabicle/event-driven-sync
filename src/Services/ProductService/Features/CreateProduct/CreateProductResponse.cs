namespace ProductService.Features.CreateProduct;

public record CreateProductResponse(
    Guid ProductId,
    string Name,
    decimal Price,
    string Category,
    DateTime CreatedAt
);