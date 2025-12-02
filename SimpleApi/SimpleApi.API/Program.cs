using SimpleApi.Application;
using SimpleApi.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddApplication();

builder.Services.AddControllers();

var app = builder.Build();

// Configure the HTTP request pipeline.
app.MapOpenApi();
app.UseSwaggerUI(c =>  
{
    c.SwaggerEndpoint("/openapi/v1.json", "My API V1"); 
});

app.UseHttpsRedirection();
app.MapControllers();

app.Run();
