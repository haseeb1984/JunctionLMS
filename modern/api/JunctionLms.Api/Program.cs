using JunctionLms.Api.Modules;
using JunctionLms.Api.Tenancy;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddAuthorization();
builder.Services.AddTenantContext();
builder.Services.AddTenantModuleEntitlements();
builder.Services.AddCors(options =>
{
    options.AddPolicy("LocalFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:5173", "http://127.0.0.1:5173")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseCors("LocalFrontend");
    app.MapOpenApi();
}

app.UseAuthorization();
app.UseTenantResolution();
app.UseTenantModuleEntitlements();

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
