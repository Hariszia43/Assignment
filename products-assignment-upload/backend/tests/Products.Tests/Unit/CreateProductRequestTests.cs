using Products.Api.Models;

namespace Products.Tests.Unit;

public class CreateProductRequestTests
{
    [Fact]
    public void Validate_ValidRequest_HasNoErrors()
    {
        var request = new CreateProductRequest("Shoe", "Red", 49.99m);

        Assert.Empty(request.Validate());
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Validate_MissingName_ReturnsNameError(string? name)
    {
        var errors = new CreateProductRequest(name, "Red", 10m).Validate();

        Assert.Equal(["Name"], errors.Keys);
    }

    [Fact]
    public void Validate_MissingColour_ReturnsColourError()
    {
        var errors = new CreateProductRequest("Shoe", "", 10m).Validate();

        Assert.Equal(["Colour"], errors.Keys);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void Validate_PriceNotPositive_ReturnsPriceError(decimal price)
    {
        var errors = new CreateProductRequest("Shoe", "Red", price).Validate();

        Assert.Equal(["Price"], errors.Keys);
    }
}
