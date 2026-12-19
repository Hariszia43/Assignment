namespace Products.Api.Models;

public record Product(Guid Id, string Name, string Colour, decimal Price);

public record CreateProductRequest(string? Name, string? Colour, decimal Price)
{
    // Returns field -> error messages. Empty when the request is valid.
    public Dictionary<string, string[]> Validate()
    {
        var errors = new Dictionary<string, string[]>();

        if (string.IsNullOrWhiteSpace(Name))
            errors[nameof(Name)] = ["Name is required."];

        if (string.IsNullOrWhiteSpace(Colour))
            errors[nameof(Colour)] = ["Colour is required."];

        if (Price <= 0)
            errors[nameof(Price)] = ["Price must be greater than 0."];

        return errors;
    }
}
