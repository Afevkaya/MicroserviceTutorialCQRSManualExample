using Microservice.Tutorial.CQRS.Manual.Example.Commands.Requests.Products;
using Microservice.Tutorial.CQRS.Manual.Example.Commands.Responses.Products;
using Microservice.Tutorial.CQRS.Manual.Example.Modals;

namespace Microservice.Tutorial.CQRS.Manual.Example.Handlers.CommandHandlers.Products;

public class CreateProductCommandHandler
{
    public CreateProductCommandResponse Create(CreateProductCommandRequest request)
    {
        var id = Guid.NewGuid();
        ApplicationDbContext.Products.Add(new Product
        {
            Id = id,
            Name = request.Name,
            Quantity = request.Quantity,
            Price = request.Price,
            CreatedDate = DateTime.UtcNow
        });

        return new CreateProductCommandResponse(id, true, "Ürün oluşturma başarılı.");
    }
}