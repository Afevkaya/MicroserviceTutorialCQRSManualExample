namespace Microservice.Tutorial.CQRS.Manual.Example.Queries.Responses.Products;

public record GetAllProductsQueryResponse(Guid Id, string Name, int Quantity, decimal Price, DateTime CreatedDate);