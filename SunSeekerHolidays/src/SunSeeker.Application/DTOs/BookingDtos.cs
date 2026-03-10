using System.ComponentModel.DataAnnotations;

namespace SunSeeker.Application.DTOs;

// ---- Response DTOs ----

public record BookingResponse(
    int Id,
    string BookingReference,
    string DestinationName,
    string DestinationCountry,
    string CustomerName,
    string CustomerEmail,
    DateTime CheckIn,
    DateTime CheckOut,
    int Nights,
    int NumberOfGuests,
    decimal SubTotal,
    decimal Discount,
    decimal Tax,
    decimal TotalCost,
    string Status,
    DateTime CreatedAt,
    DateTime? CancelledAt);

public record BookingSummaryResponse(
    int Id,
    string BookingReference,
    string DestinationName,
    DateTime CheckIn,
    DateTime CheckOut,
    int NumberOfGuests,
    decimal TotalCost,
    string Status);

// ---- Request DTOs ----

public record CreateBookingRequest
{
    [Required, Range(1, int.MaxValue)]
    public required int DestinationId { get; init; }

    [Required, Range(1, int.MaxValue)]
    public required int CustomerId { get; init; }

    [Required]
    public required DateTime CheckIn { get; init; }

    [Required]
    public required DateTime CheckOut { get; init; }

    [Required, Range(1, 20)]
    public required int NumberOfGuests { get; init; }
}

public record CancelBookingRequest
{
    [Required]
    public required string BookingReference { get; init; }
}
