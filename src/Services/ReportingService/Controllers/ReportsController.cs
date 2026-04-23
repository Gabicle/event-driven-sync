using Contracts;
using Microsoft.AspNetCore.Mvc;
using ReportingService.Features.GetProductHistory;

namespace ReportingService.Controllers;


[ApiController]
[Route("reports")]
public class ReportsController : ControllerBase
{
    private readonly GetProductHistoryHandler _handler;

    public ReportsController(GetProductHistoryHandler handler)
    {
        _handler = handler;
    }


    [HttpGet("products/{productId:guid}/history")]
    public async Task<IResult> GetProductHistory(
        Guid productId,
        CancellationToken cancellationToken)
    {
        var result = await _handler.HandleAsync(productId, cancellationToken);

        return result.ErrorType switch
        {
            ResultErrorType.None => Results.Ok(result.Value),
            ResultErrorType.NotFound => Results.NotFound(result.Error),
            _ => Results.Problem(
                                            detail: result.Error,
                                            statusCode: StatusCodes.Status500InternalServerError)
        };
    }
}
