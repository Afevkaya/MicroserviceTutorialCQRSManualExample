namespace Microservice.Tutorial.CQRS.Manual.Example.Commands.Responses.Products;

public record CreateProductCommandResponse(Guid Id, bool IsSuccess, string Message);