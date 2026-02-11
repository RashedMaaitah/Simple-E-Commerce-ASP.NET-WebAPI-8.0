namespace E_Commerce.Application.Features.Products.Queries.GetProducts;

public sealed record ProductDto(
    Guid Id,
    string Name,
    string Description,
    decimal Price,
    int Stock,
    DateTime CreatedAt
);