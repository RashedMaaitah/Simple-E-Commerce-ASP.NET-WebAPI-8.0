using E_Commerce.Application.Common;
using E_Commerce.Application.Interfaces;
using E_Commerce.Domain.Entities;
using MediatR;

namespace E_Commerce.Application.Features.Products.Commands.CreateProduct;

public class CreateProductHandler(
    IProductRepository productRepository,
    IUnitOfWork unitOfWork,
    ILogger<CreateProductHandler> logger)
    : IRequestHandler<CreateProductCommand, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        logger.LogInformation("Creating product with name: {ProductName}, price: {Price}, stock: {Stock}",
            request.Name, request.Price, request.Stock);

        var product = Product.Create(
            request.Name,
            request.Description,
            request.Price,
            request.Stock
        );

        await productRepository.AddAsync(product, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Product created successfully with ID: {ProductId}", product.Id);

        return Result<Guid>.Success(product.Id);
    }
}
