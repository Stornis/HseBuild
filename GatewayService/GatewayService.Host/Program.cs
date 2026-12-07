using GatewayService.Infrastructure;
using GatewayService.Presentation.Endpoints;
using GatewayService.UseCases;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddUseCases();
builder.Services.AddInfrastructure();
builder.Services.AddOpenApi();

var app = builder.Build();
app.UseDefaultFiles();
app.UseStaticFiles();
app.MapOpenApi();
app.UseSwaggerUI(o => o.SwaggerEndpoint("/openapi/v1.json", "Gateway"));
app.MapApiEndpoints();
app.MapGet("/health", () => Results.Ok(new { status = "ok" }));
app.Run();
