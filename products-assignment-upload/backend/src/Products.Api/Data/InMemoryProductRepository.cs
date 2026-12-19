using System.Collections.Concurrent;
using Products.Api.Models;

namespace Products.Api.Data;

// Thread-safe in-memory store. Swap for a database-backed implementation without changing the endpoints.
public class InMemoryProductRepository : IProductRepository
{
    private readonly ConcurrentDictionary<Guid, Product> _products = new();

    public Product Add(CreateProductRequest request)
    {
        var product = new Product(Guid.NewGuid(), request.Name!.Trim(), request.Colour!.Trim(), request.Price);
        _products[product.Id] = product;
        return product;
    }

    public IReadOnlyList<Product> GetAll(string? colour = null)
    {
        IEnumerable<Product> products = _products.Values;

        if (!string.IsNullOrWhiteSpace(colour))
            products = products.Where(p => p.Colour.Equals(colour.Trim(), StringComparison.OrdinalIgnoreCase));

        return products.OrderBy(p => p.Name).ToList();
    }
}
