namespace SearchService.Features.SearchProducts;

public record SearchProductsResponse(
    IReadOnlyList<SearchProductItem> Items,
    int TotalCount
);

public record SearchProductItem(
    Guid ProductId,
    string Name,
    string Description,
    decimal Price,
    string Category,
    DateTime LastIndexedAt
);
