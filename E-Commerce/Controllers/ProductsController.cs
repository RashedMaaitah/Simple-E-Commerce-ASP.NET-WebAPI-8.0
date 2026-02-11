using E_Commerce.Application.Features.Products.Commands.CreateProduct;
using E_Commerce.Application.Features.Products.Queries.GetProducts;
using MediatR;
using Microsoft.AspNetCore.Mvc;


namespace E_Commerce.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController(IMediator mediator)
    : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> CreateProduct([FromBody] CreateProductCommand command)
    {
        var result = await mediator.Send(command);

        if (!result.IsSuccess)
            return BadRequest(new { error = result.Error });

        return CreatedAtAction(nameof(CreateProduct), new { id = result.Data }, new { id = result.Data });
    }

    [HttpGet]
    public async Task<IActionResult> GetProductsPage([FromQuery] GetProductsQuery query)
    {
        var result = await mediator.Send(query);
        return Ok(result);
    }
}