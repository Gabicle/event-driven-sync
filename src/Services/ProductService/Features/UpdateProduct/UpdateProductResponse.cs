namespace ProductService.Features.UpdateProduct;

public record UpdateProductResponse(
    Guid ProductId,
    string Name,
    decimal Price,
    string Category,
    DateTime UpdatedAt
);