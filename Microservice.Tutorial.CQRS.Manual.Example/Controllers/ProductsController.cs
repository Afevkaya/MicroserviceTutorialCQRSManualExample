using Microservice.Tutorial.CQRS.Manual.Example.Commands.Requests.Products;
using Microservice.Tutorial.CQRS.Manual.Example.Handlers.CommandHandlers.Products;
using Microservice.Tutorial.CQRS.Manual.Example.Handlers.QueryHandlers.Products;
using Microservice.Tutorial.CQRS.Manual.Example.Queries.Requests.Products;
using Microsoft.AspNetCore.Mvc;

namespace Microservice.Tutorial.CQRS.Manual.Example.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController(
    CreateProductCommandHandler createProductCommandHandler, 
    DeleteProductCommandHandler deleteProductCommandHandler, 
    GetAllProductQueryHandler getAllProductQueryHandler, 
    GetByIdProductQueryHandler getByIdProductQueryHandler) : ControllerBase
{
    [HttpGet]
    public IActionResult GetAll([FromQuery]GetAllProductQueryRequest request) => Ok(getAllProductQueryHandler.GetAll(request));
    
    [HttpGet("{Id:guid}")]
    public IActionResult GetById([FromRoute]GetByIdProductQueryRequest request) => Ok(getByIdProductQueryHandler.GetById(request));
    
    [HttpPost]
    public IActionResult Create(CreateProductCommandRequest request) => Ok(createProductCommandHandler.Create(request));
    
    [HttpDelete("{Id:guid}")]
    public IActionResult Delete([FromRoute]DeleteProductCommandRequest request) => Ok(deleteProductCommandHandler.Delete(request));
}