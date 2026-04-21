namespace ProductService.Features.UpdateProduct;

public record UpdateProductRequest(
    string Name,
    string Description,
    decimal Price,
    string Category
);