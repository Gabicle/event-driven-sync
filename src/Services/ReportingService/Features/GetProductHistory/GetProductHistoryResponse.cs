namespace ReportingService.Features.GetProductHistory;

public record GetProductHistoryResponse(
    IReadOnlyList<ProductHistoryItem> Items,
    int TotalCount
);

public record ProductHistoryItem(
    Guid Id,
    Guid ProductId,
    string EventType,
    string Name,
    decimal Price,
    string Category,
    DateTime OccurredAt
);
