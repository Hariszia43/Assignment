using Products.Api.Data;
using Products.Api.Models;

namespace Products.Tests.Unit;

public class InMemoryProductRepositoryTests
{
    private readonly InMemoryProductRepository _repository = new();

    [Fact]
    public void Add_ReturnsProductWithIdAndTrimmedValues()
    {
        var product = _repository.Add(new CreateProductRequest(" Shoe ", " Red ", 10m));

        Assert.NotEqual(Guid.Empty, product.Id);
        Assert.Equal("Shoe", product.Name);
        Assert.Equal("Red", product.Colour);
        Assert.Equal(10m, product.Price);
    }

    [Fact]
    public void GetAll_WithoutColour_ReturnsAllProductsSortedByName()
    {
        _repository.Add(new CreateProductRequest("Sock", "Blue", 5m));
        _repository.Add(new CreateProductRequest("Hat", "Red", 15m));

        var products = _repository.GetAll();

        Assert.Equal(["Hat", "Sock"], products.Select(p => p.Name));
    }

    [Theory]
    [InlineData("red")]
    [InlineData("RED")]
    [InlineData(" Red ")]
    public void GetAll_WithColour_ReturnsOnlyThatColourIgnoringCase(string colour)
    {
        _repository.Add(new CreateProductRequest("Hat", "Red", 15m));
        _repository.Add(new CreateProductRequest("Sock", "Blue", 5m));

        var products = _repository.GetAll(colour);

        Assert.Equal("Hat", Assert.Single(products).Name);
    }

    [Fact]
    public void GetAll_WithUnknownColour_ReturnsEmpty()
    {
        _repository.Add(new CreateProductRequest("Hat", "Red", 15m));

        Assert.Empty(_repository.GetAll("purple"));
    }
}
