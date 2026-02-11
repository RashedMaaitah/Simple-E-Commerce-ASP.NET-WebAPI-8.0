using E_Commerce.Application.Common;
using MediatR;

namespace E_Commerce.Application.Features.Products.Queries.GetProducts;

public sealed record GetProductsQuery(
    int PageNumber = 1,
    int PageSize = 10
) : IRequest<PagedResult<ProductDto>>;