using Contracts;
using Microsoft.EntityFrameworkCore;
using SearchService.Data;

namespace SearchService.Features.SearchProducts;


public partial class SearchProductsHandler
{
    private readonly SearchDbContext _db;
    private readonly ILogger<SearchProductsHandler> _logger;

    public SearchProductsHandler(SearchDbContext db, ILogger<SearchProductsHandler> logger)
    {
        _db = db;
        _logger = logger;
    }
    public async Task<Result<SearchProductsResponse>> HandleAsync(
        SearchProductsRequest request,
        CancellationToken cancellationToken = default)
    {
        var results = await BuildSearchQueryAsync(request, cancellationToken);

        LogSearchCompleted(request.Query, results.Count);

        return Result<SearchProductsResponse>.Success(
            new SearchProductsResponse(results, results.Count)
        );
    }

    private async Task<IReadOnlyList<SearchProductItem>> BuildSearchQueryAsync(
        SearchProductsRequest request,
        CancellationToken cancellationToken)
    {
        var query = _db.ProductIndex.AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.Query))
        {
            query = query.Where(p =>
                EF.Functions.ILike(p.Name, $"%{request.Query}%") ||
                EF.Functions.ILike(p.Description, $"%{request.Query}%")
            );
        }

        if (!string.IsNullOrWhiteSpace(request.Category))
        {
            query = query.Where(p =>
                EF.Functions.ILike(p.Category, request.Category)
            );
        }

        if (request.MinPrice.HasValue)
        {
            query = query.Where(p => p.Price >= request.MinPrice.Value);
        }

        if (request.MaxPrice.HasValue)
        {
            query = query.Where(p => p.Price <= request.MaxPrice.Value);
        }

        return await query
            .OrderBy(p => p.Name)
            .Select(p => new SearchProductItem(
                p.Id,
                p.Name,
                p.Description,
                p.Price,
                p.Category,
                p.LastIndexedAt
            ))
            .ToListAsync(cancellationToken);
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "Search query '{Query}' returned {Count} results")]
    partial void LogSearchCompleted(string? query, int count);
}
