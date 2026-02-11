using Microservice.Tutorial.CQRS.Manual.Example.Modals;
using Microservice.Tutorial.CQRS.Manual.Example.Queries.Requests.Products;
using Microservice.Tutorial.CQRS.Manual.Example.Queries.Responses.Products;

namespace Microservice.Tutorial.CQRS.Manual.Example.Handlers.QueryHandlers.Products;

public class GetAllProductQueryHandler
{
    public List<GetAllProductsQueryResponse> GetAll(GetAllProductQueryRequest request)
    {
        return ApplicationDbContext.Products.Select(p =>
            new GetAllProductsQueryResponse(p.Id, p.Name, p.Quantity, p.Price, p.CreatedDate)).ToList();
    }
}