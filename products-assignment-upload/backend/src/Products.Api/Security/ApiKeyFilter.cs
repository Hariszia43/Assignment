namespace Products.Api.Security;

// Secures an endpoint: the request must send the configured key in the "X-Api-Key" header.
public class ApiKeyFilter(IConfiguration configuration) : IEndpointFilter
{
    public const string HeaderName = "X-Api-Key";

    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        var expectedKey = configuration["ApiKey"];
        var providedKey = context.HttpContext.Request.Headers[HeaderName].ToString();

        if (string.IsNullOrEmpty(expectedKey) || providedKey != expectedKey)
            return Results.Unauthorized();

        return await next(context);
    }
}
