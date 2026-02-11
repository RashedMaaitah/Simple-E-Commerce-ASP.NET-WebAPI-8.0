using E_Commerce.Application.Common;
using MediatR;

namespace E_Commerce.Application.Features.Products.Commands.CreateProduct;

public record CreateProductCommand(
    string Name,
    string Description,
    decimal Price,
    int Stock
) : IRequest<Result<Guid>>;