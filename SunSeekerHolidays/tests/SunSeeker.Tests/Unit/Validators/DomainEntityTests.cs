using SunSeeker.Domain.Entities;
using SunSeeker.Domain.Enums;
using Xunit;

namespace SunSeeker.Tests.Unit.Validators;

// ============================================================================
// DOMAIN ENTITY TESTS — testing the business rules directly
//
// These tests verify that our domain entities enforce their own invariants.
// No mocks needed — we're testing pure business logic.
//
// Tester's Insight: This is boundary value testing in action!
// For StarRating (valid: 1-5), we test: 0, 1, 5, 6.
// For MaxGuests (valid: 1-20), we test: 0, 1, 20, 21.
// ============================================================================

public class DestinationEntityTests
{
    [Fact]
    public void Create_WithValidData_ShouldSucceed()
    {
        var dest = Destination.Create("Beach Resort", "Greece", "Lovely beach", 150m, 4, AccommodationType.Hotel, 4);

        Assert.Equal("Beach Resort", dest.Name);
        Assert.Equal("Greece", dest.Country);
        Assert.Equal(150m, dest.PricePerNight);
        Assert.True(dest.IsAvailable);  // Available by default
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithInvalidName_ShouldThrow(string? invalidName)
    {
        Assert.Throws<ArgumentException>(() =>
            Destination.Create(invalidName!, "Greece", "Desc", 100m, 4, AccommodationType.Hotel, 4));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-100)]
    public void Create_WithInvalidPrice_ShouldThrow(decimal invalidPrice)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            Destination.Create("Beach", "Greece", "Desc", invalidPrice, 4, AccommodationType.Hotel, 4));
    }

    [Theory]
    [InlineData(0)]    // Below minimum (boundary)
    [InlineData(21)]   // Above maximum (boundary)
    [InlineData(-1)]
    [InlineData(100)]
    public void Create_WithInvalidMaxGuests_ShouldThrow(int invalidGuests)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            Destination.Create("Beach", "Greece", "Desc", 100m, invalidGuests, AccommodationType.Hotel, 4));
    }

    [Theory]
    [InlineData(1)]    // Minimum valid (boundary)
    [InlineData(20)]   // Maximum valid (boundary)
    [InlineData(10)]   // Middle value
    public void Create_WithValidMaxGuests_ShouldSucceed(int validGuests)
    {
        var dest = Destination.Create("Beach", "Greece", "Desc", 100m, validGuests, AccommodationType.Hotel, 4);
        Assert.Equal(validGuests, dest.MaxGuests);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(6)]
    public void Create_WithInvalidStarRating_ShouldThrow(int invalidRating)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            Destination.Create("Beach", "Greece", "Desc", 100m, 4, AccommodationType.Hotel, invalidRating));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(3)]
    [InlineData(5)]
    public void Create_WithValidStarRating_ShouldSucceed(int validRating)
    {
        var dest = Destination.Create("Beach", "Greece", "Desc", 100m, 4, AccommodationType.Hotel, validRating);
        Assert.Equal(validRating, dest.StarRating);
    }
}

public class CustomerEntityTests
{
    [Fact]
    public void Create_WithValidData_ShouldStartAsBronze()
    {
        var customer = Customer.Create("Jane", "Smith", "jane@test.com");

        Assert.Equal("Jane", customer.FirstName);
        Assert.Equal("jane@test.com", customer.Email);  // Should be lowercased
        Assert.Equal(0, customer.LoyaltyPoints);
        Assert.Equal(LoyaltyTier.Bronze, customer.Tier);
    }

    [Theory]
    [InlineData(100, LoyaltyTier.Bronze)]     //   10 points (< 100 Silver threshold)
    [InlineData(1000, LoyaltyTier.Silver)]    //  100 points (= Silver threshold)
    [InlineData(5000, LoyaltyTier.Gold)]      //  500 points (= Gold threshold)
    [InlineData(10000, LoyaltyTier.Platinum)] // 1000 points (= Platinum threshold)
    public void AddLoyaltyPoints_ShouldPromoteToCorrectTier(decimal spend, LoyaltyTier expectedTier)
    {
        var customer = Customer.Create("Jane", "Smith", "jane@test.com");

        customer.AddLoyaltyPoints(spend);

        Assert.Equal(expectedTier, customer.Tier);
    }

    [Theory]
    [InlineData(LoyaltyTier.Bronze, 0)]
    [InlineData(LoyaltyTier.Silver, 0.05)]
    [InlineData(LoyaltyTier.Gold, 0.10)]
    [InlineData(LoyaltyTier.Platinum, 0.15)]
    public void GetLoyaltyDiscount_ShouldReturnCorrectRate(LoyaltyTier tier, decimal expectedDiscount)
    {
        var customer = Customer.Create("Jane", "Smith", "jane@test.com");

        // Spend enough to reach the desired tier
        decimal spendToReachTier = tier switch
        {
            LoyaltyTier.Platinum => 10000m,
            LoyaltyTier.Gold => 5000m,
            LoyaltyTier.Silver => 1000m,
            _ => 0m
        };

        if (spendToReachTier > 0)
            customer.AddLoyaltyPoints(spendToReachTier);

        Assert.Equal(expectedDiscount, customer.GetLoyaltyDiscount());
    }
}

public class BookingEntityTests
{
    private static Destination CreateDest(decimal price = 100m, int maxGuests = 4)
    {
        var d = Destination.Create("Beach", "Greece", "Nice", price, maxGuests, AccommodationType.Hotel, 4);
        typeof(Destination).GetProperty("Id")!.SetValue(d, 1);
        return d;
    }

    private static Customer CreateCust()
    {
        var c = Customer.Create("Jane", "Smith", "jane@test.com");
        typeof(Customer).GetProperty("Id")!.SetValue(c, 1);
        return c;
    }

    [Fact]
    public void Create_WithValidData_ShouldCalculateCorrectTotal()
    {
        var dest = CreateDest(100m);
        var cust = CreateCust();

        var booking = Booking.Create(dest, cust, DateTime.UtcNow.AddDays(30), DateTime.UtcNow.AddDays(33), 2);

        Assert.Equal(3, booking.Nights);
        // SubTotal = 100 * 3 * 2 = 600, No discount (< 7 nights), Tax = 600 * 0.2 = 120
        Assert.Equal(600m, booking.SubTotal);
        Assert.Equal(0m, booking.Discount);
        Assert.Equal(120m, booking.Tax);
        Assert.Equal(720m, booking.TotalCost);
    }

    [Fact]
    public void Create_With7PlusNights_ShouldApplyLongStayDiscount()
    {
        var dest = CreateDest(100m);
        var cust = CreateCust();

        var booking = Booking.Create(dest, cust, DateTime.UtcNow.AddDays(30), DateTime.UtcNow.AddDays(37), 1);

        Assert.Equal(7, booking.Nights);
        // SubTotal = 100 * 7 * 1 = 700, Discount = 700 * 0.10 = 70
        // After discount = 630, Tax = 630 * 0.2 = 126, Total = 756
        Assert.Equal(700m, booking.SubTotal);
        Assert.Equal(70m, booking.Discount);
        Assert.Equal(126m, booking.Tax);
        Assert.Equal(756m, booking.TotalCost);
    }

    [Fact]
    public void Create_WithPastCheckIn_ShouldThrow()
    {
        var dest = CreateDest();
        var cust = CreateCust();

        Assert.Throws<ArgumentException>(() =>
            Booking.Create(dest, cust, DateTime.UtcNow.AddDays(-1), DateTime.UtcNow.AddDays(3), 2));
    }

    [Fact]
    public void Create_WithCheckOutBeforeCheckIn_ShouldThrow()
    {
        var dest = CreateDest();
        var cust = CreateCust();

        Assert.Throws<ArgumentException>(() =>
            Booking.Create(dest, cust, DateTime.UtcNow.AddDays(10), DateTime.UtcNow.AddDays(5), 2));
    }

    [Fact]
    public void Create_ExceedingMaxGuests_ShouldThrow()
    {
        var dest = CreateDest(maxGuests: 2);
        var cust = CreateCust();

        Assert.Throws<ArgumentOutOfRangeException>(() =>
            Booking.Create(dest, cust, DateTime.UtcNow.AddDays(10), DateTime.UtcNow.AddDays(15), 5));
    }

    // ---- State transition tests ----

    [Fact]
    public void Confirm_FromPending_ShouldSucceed()
    {
        var booking = Booking.Create(CreateDest(), CreateCust(), DateTime.UtcNow.AddDays(30), DateTime.UtcNow.AddDays(37), 2);
        Assert.Equal(BookingStatus.Pending, booking.Status);

        booking.Confirm();

        Assert.Equal(BookingStatus.Confirmed, booking.Status);
    }

    [Fact]
    public void Cancel_FromConfirmed_WhenFarFromCheckIn_ShouldSucceed()
    {
        var booking = Booking.Create(CreateDest(), CreateCust(), DateTime.UtcNow.AddDays(30), DateTime.UtcNow.AddDays(37), 2);
        booking.Confirm();

        booking.Cancel();

        Assert.Equal(BookingStatus.Cancelled, booking.Status);
        Assert.NotNull(booking.CancelledAt);
    }

    [Fact]
    public void Cancel_WhenAlreadyCancelled_ShouldThrow()
    {
        var booking = Booking.Create(CreateDest(), CreateCust(), DateTime.UtcNow.AddDays(30), DateTime.UtcNow.AddDays(37), 2);
        booking.Confirm();
        booking.Cancel();

        Assert.Throws<BookingException>(() => booking.Cancel());
    }

    [Fact]
    public void Complete_FromConfirmed_ShouldSucceed()
    {
        var booking = Booking.Create(CreateDest(), CreateCust(), DateTime.UtcNow.AddDays(30), DateTime.UtcNow.AddDays(37), 2);
        booking.Confirm();

        booking.Complete();

        Assert.Equal(BookingStatus.Completed, booking.Status);
    }

    [Fact]
    public void Complete_FromPending_ShouldThrow()
    {
        var booking = Booking.Create(CreateDest(), CreateCust(), DateTime.UtcNow.AddDays(30), DateTime.UtcNow.AddDays(37), 2);

        Assert.Throws<BookingException>(() => booking.Complete());
    }
}
