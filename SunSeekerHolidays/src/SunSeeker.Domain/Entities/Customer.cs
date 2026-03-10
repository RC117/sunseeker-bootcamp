using SunSeeker.Domain.Enums;

namespace SunSeeker.Domain.Entities;

// ============================================================================
// BEST PRACTICE: The Customer entity manages its own loyalty points and tier.
// No external code can directly set LoyaltyPoints — it must go through
// the AddLoyaltyPoints() method, which also handles tier promotion.
//
// This is ENCAPSULATION in action: the entity protects its business rules.
// ============================================================================

public class Customer
{
    public int Id { get; private set; }
    public string FirstName { get; private set; } = string.Empty;
    public string LastName { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string Phone { get; private set; } = string.Empty;
    public int LoyaltyPoints { get; private set; }
    public LoyaltyTier Tier { get; private set; }
    public DateTime CreatedAt { get; private set; }

    // Navigation property
    private readonly List<Booking> _bookings = [];
    public IReadOnlyCollection<Booking> Bookings => _bookings.AsReadOnly();

    private Customer() { }

    public static Customer Create(string firstName, string lastName, string email, string phone = "")
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(firstName, nameof(firstName));
        ArgumentException.ThrowIfNullOrWhiteSpace(lastName, nameof(lastName));
        ArgumentException.ThrowIfNullOrWhiteSpace(email, nameof(email));

        // BEST PRACTICE: Basic email format check in the domain.
        // More thorough validation happens at the application layer.
        if (!email.Contains('@'))
            throw new ArgumentException("Email must contain an '@' symbol.", nameof(email));

        return new Customer
        {
            FirstName = firstName.Trim(),
            LastName = lastName.Trim(),
            Email = email.Trim().ToLowerInvariant(),
            Phone = phone?.Trim() ?? string.Empty,
            LoyaltyPoints = 0,
            Tier = LoyaltyTier.Bronze,
            CreatedAt = DateTime.UtcNow
        };
    }

    public string FullName => $"{FirstName} {LastName}";

    /// <summary>
    /// Awards loyalty points based on spend. 1 point per £10 spent.
    /// Automatically promotes to a higher tier when thresholds are reached.
    /// </summary>
    public void AddLoyaltyPoints(decimal amountSpent)
    {
        if (amountSpent <= 0) return;

        int pointsEarned = (int)(amountSpent / 10m);
        LoyaltyPoints += pointsEarned;

        // Tier promotion — SOLID: the entity knows its own promotion rules
        Tier = LoyaltyPoints switch
        {
            >= 1000 => LoyaltyTier.Platinum,
            >= 500  => LoyaltyTier.Gold,
            >= 100  => LoyaltyTier.Silver,
            _       => LoyaltyTier.Bronze
        };
    }

    /// <summary>
    /// Returns the discount percentage for the customer's loyalty tier.
    /// </summary>
    public decimal GetLoyaltyDiscount() => Tier switch
    {
        LoyaltyTier.Platinum => 0.15m,
        LoyaltyTier.Gold     => 0.10m,
        LoyaltyTier.Silver   => 0.05m,
        _                    => 0m
    };

    public void UpdateContactInfo(string? firstName = null, string? lastName = null, string? phone = null)
    {
        if (firstName is not null) FirstName = firstName.Trim();
        if (lastName is not null) LastName = lastName.Trim();
        if (phone is not null) Phone = phone.Trim();
    }
}
