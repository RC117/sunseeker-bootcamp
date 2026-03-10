using SunSeeker.Application.DTOs;
using SunSeeker.Application.Interfaces;
using SunSeeker.Domain.Enums;

namespace SunSeeker.Api.Endpoints;

// ============================================================================
// BEST PRACTICE: Organise Minimal API endpoints into static extension methods.
//
// Each file handles one resource (Destinations, Bookings, Customers).
// This keeps Program.cs clean and each file focused (Single Responsibility).
//
// .NET 10 FEATURE: MapGroup() creates a prefix for all endpoints in the group.
// .NET 10 FEATURE: Built-in validation automatically validates DataAnnotations
// on request DTOs — no need for manual if-checks!
// ============================================================================

public static class DestinationEndpoints
{
    public static void MapDestinationEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/destinations")
            .WithTags("Destinations")               // Groups in Swagger UI
            .WithOpenApi();                          // Adds OpenAPI metadata

        // GET /api/destinations
        group.MapGet("/", async (
            IDestinationService service,
            string? keyword,
            decimal? minPrice,
            decimal? maxPrice,
            AccommodationType? type,
            int? minStarRating,
            CancellationToken ct) =>
        {
            // If any search parameters are provided, use search; otherwise get all
            if (keyword is not null || minPrice.HasValue || maxPrice.HasValue
                || type.HasValue || minStarRating.HasValue)
            {
                var searchRequest = new DestinationSearchRequest
                {
                    Keyword = keyword,
                    MinPrice = minPrice,
                    MaxPrice = maxPrice,
                    Type = type,
                    MinStarRating = minStarRating
                };
                var results = await service.SearchAsync(searchRequest, ct);
                return Results.Ok(results);
            }

            var destinations = await service.GetAllAsync(ct);
            return Results.Ok(destinations);
        })
        .WithName("GetDestinations")
        .WithSummary("Get all destinations or search with filters");

        // GET /api/destinations/{id}
        group.MapGet("/{id:int}", async (int id, IDestinationService service, CancellationToken ct) =>
        {
            var destination = await service.GetByIdAsync(id, ct);
            return destination is not null
                ? Results.Ok(destination)
                : Results.NotFound(new { error = $"Destination {id} not found." });
        })
        .WithName("GetDestinationById")
        .WithSummary("Get a specific destination by ID");

        // POST /api/destinations
        group.MapPost("/", async (CreateDestinationRequest request, IDestinationService service, CancellationToken ct) =>
        {
            // .NET 10: DataAnnotations on CreateDestinationRequest are
            // validated automatically BEFORE this code runs!
            var created = await service.CreateAsync(request, ct);
            return Results.Created($"/api/destinations/{created.Id}", created);
        })
        .WithName("CreateDestination")
        .WithSummary("Create a new destination");

        // PUT /api/destinations/{id}
        group.MapPut("/{id:int}", async (int id, UpdateDestinationRequest request, IDestinationService service, CancellationToken ct) =>
        {
            var updated = await service.UpdateAsync(id, request, ct);
            return Results.Ok(updated);
        })
        .WithName("UpdateDestination")
        .WithSummary("Update an existing destination");
    }
}
