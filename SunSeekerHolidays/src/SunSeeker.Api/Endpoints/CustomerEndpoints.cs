using SunSeeker.Application.DTOs;
using SunSeeker.Application.Interfaces;

namespace SunSeeker.Api.Endpoints;

public static class CustomerEndpoints
{
    public static void MapCustomerEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/customers")
            .WithTags("Customers")
            .WithOpenApi();

        group.MapGet("/", async (ICustomerService service, CancellationToken ct) =>
        {
            var customers = await service.GetAllAsync(ct);
            return Results.Ok(customers);
        })
        .WithName("GetCustomers");

        group.MapGet("/{id:int}", async (int id, ICustomerService service, CancellationToken ct) =>
        {
            var customer = await service.GetByIdAsync(id, ct);
            return customer is not null
                ? Results.Ok(customer)
                : Results.NotFound(new { error = $"Customer {id} not found." });
        })
        .WithName("GetCustomerById");

        group.MapPost("/", async (CreateCustomerRequest request, ICustomerService service, CancellationToken ct) =>
        {
            var customer = await service.CreateAsync(request, ct);
            return Results.Created($"/api/customers/{customer.Id}", customer);
        })
        .WithName("CreateCustomer");
    }
}
