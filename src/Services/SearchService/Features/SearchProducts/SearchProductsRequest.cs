namespace SearchService.Features.SearchProducts;


public record SearchProductsRequest(
    string? Query,
    string? Category,
    decimal? MinPrice,
    decimal? MaxPrice
);
