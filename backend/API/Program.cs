using System.Reflection;
using System.Text.Json;
using API.Business;
using API.Infra;
using API.Middleware;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Inventory API",
        Version = "v1",
        Description = "REST API for commercial inventory catalog management."
    });

    var apiXml = Path.Combine(AppContext.BaseDirectory, $"{Assembly.GetExecutingAssembly().GetName().Name}.xml");
    var businessXml = Path.Combine(AppContext.BaseDirectory, "API.Business.xml");

    if (File.Exists(apiXml))
    {
        options.IncludeXmlComments(apiXml);
    }

    if (File.Exists(businessXml))
    {
        options.IncludeXmlComments(businessXml);
    }
});

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddBusiness();

builder.Services.AddCors(options =>
{
    options.AddPolicy("NuxtFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:3000")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Inventory API v1");
        options.RoutePrefix = "swagger";
    });
}

app.UseExceptionHandler();

app.UseCors("NuxtFrontend");

app.UseAuthorization();

app.MapControllers();

app.Run();

public partial class Program;
