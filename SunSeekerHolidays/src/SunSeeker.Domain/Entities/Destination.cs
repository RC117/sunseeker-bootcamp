using SunSeeker.Domain.Enums;

namespace SunSeeker.Domain.Entities;

// ============================================================================
// BEST PRACTICE: Domain entities encapsulate both data AND business rules.
//
// Key principles applied here:
//   1. ENCAPSULATION — Properties have controlled access (private set where needed)
//   2. VALIDATION — The entity protects its own invariants
//   3. RICH DOMAIN MODEL — Business logic lives IN the entity, not in services
//
// Tester's Insight: Each business rule in this class is a test case waiting
// to be written. "MaxGuests must be between 1 and 20" = boundary value test!
// ============================================================================

public class Destination
{
    public int Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Country { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public decimal PricePerNight { get; private set; }
    public int MaxGuests { get; private set; }
    public AccommodationType Type { get; private set; }
    public int StarRating { get; private set; }
    public bool IsAvailable { get; private set; }
    public string ImageUrl { get; private set; } = string.Empty;
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    // Navigation property — a destination has many bookings
    // BEST PRACTICE: Use IReadOnlyCollection to prevent external code from
    // adding/removing bookings directly. They must go through domain methods.
    private readonly List<Booking> _bookings = [];
    public IReadOnlyCollection<Booking> Bookings => _bookings.AsReadOnly();

    // EF Core needs a parameterless constructor, but we make it private
    // so only EF can use it — external code must use the factory method.
    private Destination() { }

    /// <summary>
    /// Factory method — the ONLY way to create a new Destination.
    /// This ensures all validation runs on creation.
    /// </summary>
    public static Destination Create(
        string name,
        string country,
        string description,
        decimal pricePerNight,
        int maxGuests,
        AccommodationType type,
        int starRating,
        string imageUrl = "")
    {
        // BEST PRACTICE: Guard clauses — validate early, fail fast
        ArgumentException.ThrowIfNullOrWhiteSpace(name, nameof(name));
        ArgumentException.ThrowIfNullOrWhiteSpace(country, nameof(country));

        if (pricePerNight <= 0)
            throw new ArgumentOutOfRangeException(nameof(pricePerNight), "Price must be greater than zero.");

        if (maxGuests is < 1 or > 20)
            throw new ArgumentOutOfRangeException(nameof(maxGuests), "Max guests must be between 1 and 20.");

        if (starRating is < 1 or > 5)
            throw new ArgumentOutOfRangeException(nameof(starRating), "Star rating must be between 1 and 5.");

        return new Destination
        {
            Name = name.Trim(),
            Country = country.Trim(),
            Description = description?.Trim() ?? string.Empty,
            PricePerNight = pricePerNight,
            MaxGuests = maxGuests,
            Type = type,
            StarRating = starRating,
            IsAvailable = true,
            ImageUrl = imageUrl?.Trim() ?? string.Empty,
            CreatedAt = DateTime.UtcNow
        };
    }

    /// <summary>
    /// Update destination details. Only changes non-null/non-default values.
    /// </summary>
    public void Update(
        string? name = null,
        string? country = null,
        string? description = null,
        decimal? pricePerNight = null,
        int? maxGuests = null,
        int? starRating = null)
    {
        if (name is not null)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(name, nameof(name));
            Name = name.Trim();
        }

        if (country is not null)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(country, nameof(country));
            Country = country.Trim();
        }

        if (description is not null) Description = description.Trim();

        if (pricePerNight.HasValue)
        {
            if (pricePerNight.Value <= 0)
                throw new ArgumentOutOfRangeException(nameof(pricePerNight));
            PricePerNight = pricePerNight.Value;
        }

        if (maxGuests.HasValue)
        {
            if (maxGuests.Value is < 1 or > 20)
                throw new ArgumentOutOfRangeException(nameof(maxGuests));
            MaxGuests = maxGuests.Value;
        }

        if (starRating.HasValue)
        {
            if (starRating.Value is < 1 or > 5)
                throw new ArgumentOutOfRangeException(nameof(starRating));
            StarRating = starRating.Value;
        }

        UpdatedAt = DateTime.UtcNow;
    }

    public void SetAvailability(bool isAvailable)
    {
        IsAvailable = isAvailable;
        UpdatedAt = DateTime.UtcNow;
    }
}
