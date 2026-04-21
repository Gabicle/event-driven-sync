using Contracts;
using Microsoft.AspNetCore.Mvc;
using ProductService.Features.CreateProduct;
using ProductService.Features.UpdateProduct;

namespace ProductService.Controllers;


[ApiController]
[Route("products")]
public class ProductsController : ControllerBase
{
    private readonly CreateProductHandler _createHandler;
    private readonly UpdateProductHandler _updateHandler;

    public ProductsController(
        CreateProductHandler createHandler,
        UpdateProductHandler updateHandler)
    {
        _createHandler = createHandler;
        _updateHandler = updateHandler;
    }


    [HttpPost]
    public async Task<IResult> CreateProduct(
        [FromBody] CreateProductRequest request,
        CancellationToken cancellationToken)
    {
        Result<CreateProductResponse> result = await _createHandler.HandleAsync(request, cancellationToken);

        return result.ErrorType switch
        {
            ResultErrorType.None => Results.Created(
                $"/products/{result.Value!.ProductId}",
                result.Value),
            ResultErrorType.Validation => Results.BadRequest(result.Error),
            _ => Results.Problem(
                detail: result.Error,
                statusCode: StatusCodes.Status500InternalServerError)
        };
    }


    [HttpPut("{productId:guid}")]
    public async Task<IResult> UpdateProduct(
        Guid productId,
        [FromBody] UpdateProductRequest request,
        CancellationToken cancellationToken)
    {
        Result<UpdateProductResponse> result = await _updateHandler.HandleAsync(productId, request, cancellationToken);

        return result.ErrorType switch
        {
            ResultErrorType.None => Results.Ok(result.Value),
            ResultErrorType.NotFound => Results.NotFound(result.Error),
            ResultErrorType.Validation => Results.BadRequest(result.Error),
            _ => Results.Problem(
                detail: result.Error,
                statusCode: StatusCodes.Status500InternalServerError)
        };
    }
}
