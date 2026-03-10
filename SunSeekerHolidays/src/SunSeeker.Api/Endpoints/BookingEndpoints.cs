using SunSeeker.Application.DTOs;
using SunSeeker.Application.Interfaces;

namespace SunSeeker.Api.Endpoints;

public static class BookingEndpoints
{
    public static void MapBookingEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/bookings")
            .WithTags("Bookings")
            .WithOpenApi();

        // GET /api/bookings
        group.MapGet("/", async (IBookingService service, CancellationToken ct) =>
        {
            var bookings = await service.GetAllAsync(ct);
            return Results.Ok(bookings);
        })
        .WithName("GetBookings")
        .WithSummary("Get all bookings");

        // GET /api/bookings/{id}
        group.MapGet("/{id:int}", async (int id, IBookingService service, CancellationToken ct) =>
        {
            var booking = await service.GetByIdAsync(id, ct);
            return booking is not null
                ? Results.Ok(booking)
                : Results.NotFound(new { error = $"Booking {id} not found." });
        })
        .WithName("GetBookingById");

        // GET /api/bookings/reference/{reference}
        group.MapGet("/reference/{reference}", async (string reference, IBookingService service, CancellationToken ct) =>
        {
            var booking = await service.GetByReferenceAsync(reference, ct);
            return booking is not null
                ? Results.Ok(booking)
                : Results.NotFound(new { error = $"Booking '{reference}' not found." });
        })
        .WithName("GetBookingByReference")
        .WithSummary("Look up a booking by its reference number");

        // GET /api/bookings/customer/{customerId}
        group.MapGet("/customer/{customerId:int}", async (int customerId, IBookingService service, CancellationToken ct) =>
        {
            var bookings = await service.GetByCustomerIdAsync(customerId, ct);
            return Results.Ok(bookings);
        })
        .WithName("GetBookingsByCustomer");

        // POST /api/bookings
        group.MapPost("/", async (CreateBookingRequest request, IBookingService service, CancellationToken ct) =>
        {
            var booking = await service.CreateAsync(request, ct);
            return Results.Created($"/api/bookings/{booking.Id}", booking);
        })
        .WithName("CreateBooking")
        .WithSummary("Create a new booking");

        // POST /api/bookings/{reference}/confirm
        group.MapPost("/{reference}/confirm", async (string reference, IBookingService service, CancellationToken ct) =>
        {
            var booking = await service.ConfirmAsync(reference, ct);
            return Results.Ok(booking);
        })
        .WithName("ConfirmBooking");

        // POST /api/bookings/{reference}/cancel
        group.MapPost("/{reference}/cancel", async (string reference, IBookingService service, CancellationToken ct) =>
        {
            var booking = await service.CancelAsync(reference, ct);
            return Results.Ok(booking);
        })
        .WithName("CancelBooking");
    }
}
