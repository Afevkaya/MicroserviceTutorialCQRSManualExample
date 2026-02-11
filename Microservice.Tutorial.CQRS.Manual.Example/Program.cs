using Microservice.Tutorial.CQRS.Manual.Example.Handlers.CommandHandlers.Products;
using Microservice.Tutorial.CQRS.Manual.Example.Handlers.QueryHandlers.Products;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<CreateProductCommandHandler>().AddSingleton<DeleteProductCommandHandler>()
    .AddSingleton<GetAllProductQueryHandler>().AddSingleton<GetByIdProductQueryHandler>();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();
