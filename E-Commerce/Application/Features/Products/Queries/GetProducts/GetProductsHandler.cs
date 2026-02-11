using E_Commerce.Application.Common;
using E_Commerce.Application.Features.Products.Commands.CreateProduct;
using E_Commerce.Application.Interfaces;
using E_Commerce.Extensions;
using MediatR;

namespace E_Commerce.Application.Features.Products.Queries.GetProducts;

public class GetProductsHandler(
    IProductRepository productRepository,
    ILogger<CreateProductHandler> logger)
    : IRequestHandler<GetProductsQuery, PagedResult<ProductDto>>
{
    public async Task<PagedResult<ProductDto>> Handle(GetProductsQuery request, CancellationToken cancellationToken)
    {
        logger.LogInformation("Retrieving products for page {PageNumber} with page size {PageSize}",
            request.PageNumber, request.PageSize);

        var productsQuery = productRepository.GetAll()
            .OrderByDescending(p => p.CreatedAt); // consistent ordering for paging

        var pagedProducts = await productsQuery.ToPagedResultAsync(
            p => new ProductDto(
                p.Id,
                p.Name,
                p.Description,
                p.Price,
                p.Stock,
                p.CreatedAt
            ),
            request.PageNumber,
            request.PageSize,
            cancellationToken
        );

        return pagedProducts;
    }
}
