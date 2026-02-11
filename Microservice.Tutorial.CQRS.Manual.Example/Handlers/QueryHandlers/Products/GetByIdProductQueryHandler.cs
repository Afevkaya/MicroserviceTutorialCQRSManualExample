using Microservice.Tutorial.CQRS.Manual.Example.Modals;
using Microservice.Tutorial.CQRS.Manual.Example.Queries.Requests.Products;
using Microservice.Tutorial.CQRS.Manual.Example.Queries.Responses.Products;

namespace Microservice.Tutorial.CQRS.Manual.Example.Handlers.QueryHandlers.Products;

public class GetByIdProductQueryHandler
{
    public GetByIdProductQueryResponse GetById(GetByIdProductQueryRequest request)
    {
        var product = ApplicationDbContext.Products.Find(p => p.Id == request.Id);
        if (product == null) return null;
        return new GetByIdProductQueryResponse(product.Id, product.Name, product.Quantity, product.Price, product.CreatedDate);
    }
}