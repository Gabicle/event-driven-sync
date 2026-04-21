namespace ProductService.Features.CreateProduct;

public record CreateProductRequest(
    string Name,
    string Description,
    decimal Price,
    string Category
);