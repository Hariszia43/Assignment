using Products.Api.Data;
using Products.Api.Models;
using Products.Api.Security;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<IProductRepository, InMemoryProductRepository>();

var app = builder.Build();

// Anonymous health check.
app.MapGet("/health", () => Results.Ok("OK"));

// Secured product endpoints (API key required).
var products = app.MapGroup("/api/products").AddEndpointFilter<ApiKeyFilter>();

// GET /api/products            -> all products
// GET /api/products?colour=red -> only red products
products.MapGet("/", (string? colour, IProductRepository repository) =>
    Results.Ok(repository.GetAll(colour)));

products.MapPost("/", (CreateProductRequest request, IProductRepository repository) =>
{
    var errors = request.Validate();
    if (errors.Count > 0)
        return Results.ValidationProblem(errors);

    var product = repository.Add(request);
    return Results.Created($"/api/products/{product.Id}", product);
});

app.Run();

// Lets the integration tests start the app with WebApplicationFactory<Program>.
public partial class Program;
