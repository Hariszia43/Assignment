using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Products.Api.Models;

namespace Products.Tests.Integration;

// Starts the real API in memory and calls it over HTTP.
// Each test gets a fresh app, so the in-memory product list starts empty.
public class ProductsApiTests : IDisposable
{
    private const string ApiKey = "test-api-key";
    private readonly WebApplicationFactory<Program> _factory;

    public ProductsApiTests()
    {
        _factory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder => builder.UseSetting("ApiKey", ApiKey));
    }

    public void Dispose() => _factory.Dispose();

    private HttpClient ClientWithKey(string key = ApiKey)
    {
        var client = _factory.CreateClient();
        client.DefaultRequestHeaders.Add("X-Api-Key", key);
        return client;
    }

    [Fact]
    public async Task Health_IsAnonymousAndReturnsOk()
    {
        var response = await _factory.CreateClient().GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GetProducts_WithoutApiKey_Returns401()
    {
        var response = await _factory.CreateClient().GetAsync("/api/products");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task CreateProduct_WithWrongApiKey_Returns401()
    {
        var response = await ClientWithKey("wrong-key")
            .PostAsJsonAsync("/api/products", new CreateProductRequest("Shoe", "Red", 10m));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task CreateProduct_ValidRequest_Returns201WithProduct()
    {
        var response = await ClientWithKey()
            .PostAsJsonAsync("/api/products", new CreateProductRequest("Shoe", "Red", 49.99m));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var product = await response.Content.ReadFromJsonAsync<Product>();
        Assert.Equal("Shoe", product!.Name);
        Assert.Equal("Red", product.Colour);
        Assert.Equal(49.99m, product.Price);
    }

    [Fact]
    public async Task CreateProduct_InvalidRequest_Returns400()
    {
        var response = await ClientWithKey()
            .PostAsJsonAsync("/api/products", new CreateProductRequest("", "", 0));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task GetProducts_ReturnsAllProductsAsJson()
    {
        var client = ClientWithKey();
        await client.PostAsJsonAsync("/api/products", new CreateProductRequest("Shoe", "Red", 10m));
        await client.PostAsJsonAsync("/api/products", new CreateProductRequest("Sock", "Blue", 5m));

        var response = await client.GetAsync("/api/products");

        Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);
        var products = await response.Content.ReadFromJsonAsync<List<Product>>();
        Assert.Equal(2, products!.Count);
    }

    [Fact]
    public async Task GetProducts_FilteredByColour_ReturnsOnlyThatColour()
    {
        var client = ClientWithKey();
        await client.PostAsJsonAsync("/api/products", new CreateProductRequest("Shoe", "Red", 10m));
        await client.PostAsJsonAsync("/api/products", new CreateProductRequest("Sock", "Blue", 5m));

        var products = await client.GetFromJsonAsync<List<Product>>("/api/products?colour=red");

        Assert.Equal("Shoe", Assert.Single(products!).Name);
    }
}
