using Contracts;
using Microsoft.EntityFrameworkCore;
using ReportingService.Data;

namespace ReportingService.Features.GetProductHistory;


public partial class GetProductHistoryHandler
{
    private readonly ReportingDbContext _db;
    private readonly ILogger<GetProductHistoryHandler> _logger;

    public GetProductHistoryHandler(
        ReportingDbContext db,
        ILogger<GetProductHistoryHandler> logger)
    {
        _db = db;
        _logger = logger;
    }


    public async Task<Result<GetProductHistoryResponse>> HandleAsync(
        Guid productId,
        CancellationToken cancellationToken = default)
    {
        var history = await FetchHistoryAsync(productId, cancellationToken);

        if (history.Count == 0)
        {
            return Result<GetProductHistoryResponse>.Failure(
                $"No history found for product {productId}.",
                ResultErrorType.NotFound
            );
        }

        LogHistoryRetrieved(productId, history.Count);

        return Result<GetProductHistoryResponse>.Success(
            new GetProductHistoryResponse(history, history.Count)
        );
    }

    private async Task<IReadOnlyList<ProductHistoryItem>> FetchHistoryAsync(
        Guid productId,
        CancellationToken cancellationToken) =>
        await _db.ProductChangeLogs
            .Where(p => p.ProductId == productId)
            .OrderBy(p => p.OccurredAt)
            .Select(p => new ProductHistoryItem(
                p.Id,
                p.ProductId,
                p.EventType,
                p.Name,
                p.Price,
                p.Category,
                p.OccurredAt
            ))
            .ToListAsync(cancellationToken);

    [LoggerMessage(Level = LogLevel.Information,
        Message = "Retrieved {Count} history entries for product {ProductId}")]
    partial void LogHistoryRetrieved(Guid productId, int count);
}
