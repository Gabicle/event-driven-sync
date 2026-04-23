using Contracts;
using Microsoft.AspNetCore.Mvc;
using SearchService.Features.SearchProducts;

namespace SearchService.Controllers;


[ApiController]
[Route("search")]
public class SearchController : ControllerBase
{
    private readonly SearchProductsHandler _handler;

    public SearchController(SearchProductsHandler handler)
    {
        _handler = handler;
    }


    [HttpGet]
    public async Task<IResult> Search(
        [FromQuery] string? query,
        [FromQuery] string? category,
        [FromQuery] decimal? minPrice,
        [FromQuery] decimal? maxPrice,
        CancellationToken cancellationToken)
    {
        var request = new SearchProductsRequest(query, category, minPrice, maxPrice);
        var result = await _handler.HandleAsync(request, cancellationToken);

        return result.ErrorType switch
        {
            ResultErrorType.None => Results.Ok(result.Value),
            _ => Results.Problem(
                detail: result.Error,
                statusCode: StatusCodes.Status500InternalServerError)
        };
    }
}
