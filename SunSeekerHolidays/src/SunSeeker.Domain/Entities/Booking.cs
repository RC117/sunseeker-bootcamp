using SunSeeker.Domain.Enums;
using SunSeeker.Domain.Exceptions;

namespace SunSeeker.Domain.Entities;

// ============================================================================
// BEST PRACTICE: The Booking entity is the heart of the domain. It:
//   1. Generates its own reference number (business identity)
//   2. Calculates its own total (business rule)
//   3. Controls its own lifecycle (Confirm, Cancel, Complete)
//   4. Validates state transitions (can't cancel a completed booking)
//
// Tester's Insight: State transitions are a classic test design technique.
// Think of a state diagram: Pending → Confirmed → Completed, or
// Pending → Cancelled. Test every valid AND invalid transition!
// ============================================================================

public class Booking
{
    // ---- Constants for business rules (no magic numbers!) ----
    private const decimal VatRate = 0.20m;
    private const decimal LongStayDiscountRate = 0.10m;
    private const int LongStayThresholdNights = 7;
    private const int CancellationDeadlineHours = 48;

    public int Id { get; private set; }
    public string BookingReference { get; private set; } = string.Empty;
    public int DestinationId { get; private set; }
    public int CustomerId { get; private set; }
    public DateTime CheckIn { get; private set; }
    public DateTime CheckOut { get; private set; }
    public int NumberOfGuests { get; private set; }
    public decimal SubTotal { get; private set; }
    public decimal Discount { get; private set; }
    public decimal Tax { get; private set; }
    public decimal TotalCost { get; private set; }
    public BookingStatus Status { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? CancelledAt { get; private set; }

    // Navigation properties
    public Destination Destination { get; private set; } = null!;
    public Customer Customer { get; private set; } = null!;

    private Booking() { }

    /// <summary>
    /// Creates a new booking with automatic price calculation.
    /// BEST PRACTICE: All the creation logic is in one place, validated once.
    /// </summary>
    public static Booking Create(
        Destination destination,
        Customer customer,
        DateTime checkIn,
        DateTime checkOut,
        int numberOfGuests)
    {
        // ---- Guard clauses: validate all inputs up front ----
        ArgumentNullException.ThrowIfNull(destination, nameof(destination));
        ArgumentNullException.ThrowIfNull(customer, nameof(customer));

        if (checkIn.Date < DateTime.UtcNow.Date)
            throw new ArgumentException("Check-in date cannot be in the past.", nameof(checkIn));

        if (checkOut <= checkIn)
            throw new ArgumentException("Check-out must be after check-in.", nameof(checkOut));

        if (numberOfGuests < 1)
            throw new ArgumentOutOfRangeException(nameof(numberOfGuests), "At least one guest is required.");

        if (numberOfGuests > destination.MaxGuests)
            throw new ArgumentOutOfRangeException(nameof(numberOfGuests),
                $"Maximum {destination.MaxGuests} guests allowed for {destination.Name}.");

        if (!destination.IsAvailable)
            throw new DestinationFullException(destination.Name, checkIn, checkOut);

        var booking = new Booking
        {
            BookingReference = GenerateReference(),
            DestinationId = destination.Id,
            CustomerId = customer.Id,
            Destination = destination,
            Customer = customer,
            CheckIn = checkIn.Date,
            CheckOut = checkOut.Date,
            NumberOfGuests = numberOfGuests,
            Status = BookingStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };

        // Calculate pricing
        booking.CalculateTotal(customer.GetLoyaltyDiscount());

        return booking;
    }

    // ---- State transitions ----

    public void Confirm()
    {
        if (Status != BookingStatus.Pending)
            throw new BookingException($"Cannot confirm a booking that is '{Status}'.", BookingReference);

        Status = BookingStatus.Confirmed;
    }

    public void Cancel()
    {
        if (Status is BookingStatus.Cancelled or BookingStatus.Completed)
            throw new BookingException($"Cannot cancel a booking that is '{Status}'.", BookingReference);

        // Business rule: cannot cancel within 48 hours of check-in
        if (CheckIn <= DateTime.UtcNow.AddHours(CancellationDeadlineHours))
            throw new CancellationDeadlineException(BookingReference);

        Status = BookingStatus.Cancelled;
        CancelledAt = DateTime.UtcNow;
    }

    public void Complete()
    {
        if (Status != BookingStatus.Confirmed)
            throw new BookingException($"Cannot complete a booking that is '{Status}'.", BookingReference);

        Status = BookingStatus.Completed;
    }

    // ---- Computed properties ----

    public int Nights => (CheckOut - CheckIn).Days;

    // ---- Private helpers ----

    private void CalculateTotal(decimal loyaltyDiscountRate)
    {
        SubTotal = Destination.PricePerNight * Nights * NumberOfGuests;

        // Apply long-stay discount
        decimal discountRate = Nights >= LongStayThresholdNights
            ? LongStayDiscountRate
            : 0m;

        // Apply the better of long-stay or loyalty discount (not both)
        // BEST PRACTICE: be explicit about business rules in code comments
        discountRate = Math.Max(discountRate, loyaltyDiscountRate);

        Discount = SubTotal * discountRate;
        decimal discountedTotal = SubTotal - Discount;

        Tax = discountedTotal * VatRate;
        TotalCost = discountedTotal + Tax;
    }

    private static string GenerateReference()
    {
        // Format: SS-YYYYMMDD-XXXX (e.g., SS-20260715-4827)
        return $"SS-{DateTime.UtcNow:yyyyMMdd}-{Random.Shared.Next(1000, 9999)}";
    }
}
