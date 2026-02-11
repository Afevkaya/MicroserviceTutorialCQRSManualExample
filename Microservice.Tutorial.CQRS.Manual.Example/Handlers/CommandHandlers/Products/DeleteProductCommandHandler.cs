using Microservice.Tutorial.CQRS.Manual.Example.Commands.Requests.Products;
using Microservice.Tutorial.CQRS.Manual.Example.Commands.Responses.Products;
using Microservice.Tutorial.CQRS.Manual.Example.Modals;

namespace Microservice.Tutorial.CQRS.Manual.Example.Handlers.CommandHandlers.Products;

public class DeleteProductCommandHandler
{
    public DeleteProductCommandResponse Delete(DeleteProductCommandRequest request)
    {
        var product = ApplicationDbContext.Products.Find(p => p.Id == request.Id);
        if(product != null) ApplicationDbContext.Products.Remove(product);
        return new DeleteProductCommandResponse(true, "Ürün silme başarılı.");
    }
}