using ConsoleToWebAPI.Repository;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllers();

// ✅ Register interface with implementation
//builder.Services.AddSingleton<IProductRepository, ProductRepository>();
//builder.Services.AddScoped<IProductRepository, ProductRepository>();

//builder.Services.AddTransient<IProductRepository, TestRepository>();
builder.Services.AddTransient<IProductRepository, ProductRepository>();



// Add Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "ConsoleToWebAPI",
        Version = "v1",
        Description = "Demo Web API with Products"
    });
});

var app = builder.Build();

// Enable Swagger middleware
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "ConsoleToWebAPI v1");
});

// Enable HTTPS redirection
app.UseHttpsRedirection();

// Map controllers
app.MapControllers();

// Default route
app.MapGet("/", () => "Hello from .NET 8 Web API!");

app.Run();