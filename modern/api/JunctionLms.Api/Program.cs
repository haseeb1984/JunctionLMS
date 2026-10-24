var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapGet("/health", () => Results.Ok(new
{
    status = "ok",
    service = "junction-lms-api"
}))
.WithName("HealthCheck")
.WithTags("Operations");

app.MapGet("/", () => Results.Ok(new
{
    name = "Junction LMS API",
    status = "scaffold",
    documentation = "/openapi/v1.json"
}))
.WithName("ApiRoot")
.WithTags("Operations");

app.Run();

public partial class Program { }
