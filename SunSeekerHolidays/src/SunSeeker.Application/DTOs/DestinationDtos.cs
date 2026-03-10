using SunSeeker.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace SunSeeker.Application.DTOs;

// ============================================================================
// BEST PRACTICE: DTOs (Data Transfer Objects) are separate from domain entities.
//
// Why not just return the entity directly?
//   1. You might expose internal fields (like navigation properties) by accident
//   2. You can't easily version your API if the entity shape IS the API shape
//   3. Circular references (Booking → Destination → Bookings) cause JSON issues
//   4. You control exactly what the client sees
//
// We use C# RECORDS for DTOs — they're immutable, concise, and perfect for
// data that just flows in/out without behaviour.
//
// .NET 10 FEATURE: The [Required] and other DataAnnotations attributes
// are now validated automatically by the built-in Minimal API validation!
// ============================================================================

// ---- Response DTOs (what we send TO the client) ----

public record DestinationResponse(
    int Id,
    string Name,
    string Country,
    string Description,
    decimal PricePerNight,
    int MaxGuests,
    string AccommodationType,
    int StarRating,
    bool IsAvailable,
    string ImageUrl);

public record DestinationSummaryResponse(
    int Id,
    string Name,
    string Country,
    decimal PricePerNight,
    string AccommodationType,
    int StarRating,
    bool IsAvailable);

// ---- Request DTOs (what we receive FROM the client) ----

public record CreateDestinationRequest
{
    [Required, StringLength(100, MinimumLength = 2)]
    public required string Name { get; init; }

    [Required, StringLength(100, MinimumLength = 2)]
    public required string Country { get; init; }

    [StringLength(500)]
    public string Description { get; init; } = string.Empty;

    [Required, Range(0.01, 99999.99)]
    public required decimal PricePerNight { get; init; }

    [Required, Range(1, 20)]
    public required int MaxGuests { get; init; }

    [Required]
    public required AccommodationType Type { get; init; }

    [Required, Range(1, 5)]
    public required int StarRating { get; init; }

    public string ImageUrl { get; init; } = string.Empty;
}

public record UpdateDestinationRequest
{
    [StringLength(100, MinimumLength = 2)]
    public string? Name { get; init; }

    [StringLength(100, MinimumLength = 2)]
    public string? Country { get; init; }

    [StringLength(500)]
    public string? Description { get; init; }

    [Range(0.01, 99999.99)]
    public decimal? PricePerNight { get; init; }

    [Range(1, 20)]
    public int? MaxGuests { get; init; }

    [Range(1, 5)]
    public int? StarRating { get; init; }
}

// ---- Search/Filter DTO ----

public record DestinationSearchRequest
{
    public string? Keyword { get; init; }
    public decimal? MinPrice { get; init; }
    public decimal? MaxPrice { get; init; }
    public AccommodationType? Type { get; init; }
    public int? MinStarRating { get; init; }
}
