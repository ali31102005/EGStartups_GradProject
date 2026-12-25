using EGStartups_Application.Features.Products.Commands.CreateProduct;
using EGStartups_Application.Features.Products.Commands.DeleteProduct;
using EGStartups_Application.Features.Products.Commands.SetProductStatus;
using EGStartups_Application.Features.Products.Commands.UpdateProduct;
using EGStartups_Application.Features.Products.Contracts;
using EGStartups_Application.Features.Products.Queries.GetMyProducts;
using EGStartups_Application.Features.Products.Queries.GetProducts;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EGStartups_Api.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public sealed class ProductsController(IMediator mediator) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(int), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Create(
        [FromBody] CreateProductCommand command,
        CancellationToken cancellationToken)
    {
        var productId = await mediator.Send(command, cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { id = productId },
            productId);
    }

    [AllowAnonymous]
    [HttpGet]
    [ProducesResponseType(typeof(GetProductsResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Browse(
        [FromQuery] GetProductsQuery query,
        CancellationToken cancellationToken)
    {
        var products = await mediator.Send(query, cancellationToken);
        return Ok(products);
    }

    [HttpGet("my")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetAll(
        CancellationToken cancellationToken)
    {
        var products = await mediator.Send(
            new GetMyProductsQuery(),
            cancellationToken);

        return Ok(products);
    }

    [AllowAnonymous]
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ProductDetailsResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        var product = await mediator.Send(
            new GetProductDetailsQuery(id),
            cancellationToken);

        return Ok(product);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] UpdateProductRequest request,
        CancellationToken cancellationToken)
    {
        var command = new UpdateProductCommand(
            id,
            request.Name,
            request.Description,
            request.Price,
            request.Stock,
            request.ReleaseDate,
            request.CategoryId);

        await mediator.Send(command, cancellationToken);

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(
        int id,
        CancellationToken cancellationToken)
    {
        await mediator.Send(new DeleteProductCommand(id), cancellationToken);

        return NoContent();
    }

    [HttpPatch("{id:int}/status")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> SetStatus(
        int id,
        [FromBody] SetProductStatusRequest request,
        CancellationToken cancellationToken)
    {
        var isActive = request.IsActive;

        if (isActive is null)
        {
            return BadRequest("The IsActive field is required.");
        }

        await mediator.Send(
            new SetProductStatusCommand(id, isActive.Value),
            cancellationToken);

        return NoContent();
    }
}
