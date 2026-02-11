namespace Microservice.Tutorial.CQRS.Manual.Example.Commands.Requests.Products;

public record CreateProductCommandRequest(string Name, int Quantity, decimal Price, DateTime CreatedDate);