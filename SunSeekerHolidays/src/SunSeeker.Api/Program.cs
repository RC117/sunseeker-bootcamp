using Microsoft.EntityFrameworkCore;
using SunSeeker.Api.Endpoints;
using SunSeeker.Api.Extensions;
using SunSeeker.Api.Middleware;
using SunSeeker.Infrastructure.Data;

// ============================================================================
// Program.cs — The entry point and composition root of the application.
//
// .NET 10 uses "top-level statements" — no Main() method or Program class needed.
// This file wires everything together: DI, middleware, endpoints, and database.
//
// BEST PRACTICE: This file should be SHORT. All the detail lives in
// extension methods (ServiceRegistration) and endpoint classes.
// ============================================================================

var builder = WebApplication.CreateBuilder(args);

// ---- Register all services (repositories, services, DbContext) ----
builder.Services.AddSunSeekerServices(builder.Configuration);

// ---- Swagger / OpenAPI for API documentation ----
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new()
    {
        Title = "SunSeeker Holidays API",
        Version = "v1",
        Description = "A holiday booking API built with .NET 10 best practices. " +
                      "Part of the C# Developer Bootcamp — From Tester to Coder."
    });
});

// ---- CORS — allow the HTML frontend to call the API ----
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.AllowAnyOrigin()     // In production, restrict this to your domain
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// ---- Middleware pipeline (order matters!) ----

// Global exception handler — catches all unhandled exceptions
app.UseMiddleware<ExceptionHandlingMiddleware>();

// Swagger UI — available in development
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "SunSeeker API v1");
        options.RoutePrefix = "swagger";
    });
}

app.UseCors("AllowFrontend");

// ---- Serve the HTML frontend from wwwroot ----
app.UseStaticFiles();

// ---- Map API endpoints ----
app.MapDestinationEndpoints();
app.MapBookingEndpoints();
app.MapCustomerEndpoints();

// ---- Redirect root to the frontend ----
app.MapGet("/", () => Results.Redirect("/index.html"));

// ---- Ensure database is created and seeded on startup ----
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<SunSeekerDbContext>();
    db.Database.EnsureCreated();
}

app.Run();

// BEST PRACTICE: Make the Program class accessible for integration tests.
// WebApplicationFactory<Program> needs this to create a test server.
public partial class Program { }
