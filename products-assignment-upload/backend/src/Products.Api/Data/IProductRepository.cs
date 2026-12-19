using Products.Api.Models;

namespace Products.Api.Data;

public interface IProductRepository
{
    Product Add(CreateProductRequest request);

    // Returns all products, or only those of the given colour (case-insensitive).
    IReadOnlyList<Product> GetAll(string? colour = null);
}
