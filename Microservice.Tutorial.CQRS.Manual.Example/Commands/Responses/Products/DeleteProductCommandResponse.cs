namespace Microservice.Tutorial.CQRS.Manual.Example.Commands.Responses.Products;

public record DeleteProductCommandResponse(bool IsSuccess, string Message);