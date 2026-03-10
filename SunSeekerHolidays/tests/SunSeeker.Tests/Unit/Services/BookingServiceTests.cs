using Moq;
using SunSeeker.Application.DTOs;
using SunSeeker.Application.Services;
using SunSeeker.Domain.Entities;
using SunSeeker.Domain.Enums;
using SunSeeker.Domain.Exceptions;
using SunSeeker.Domain.Interfaces;
using Xunit;

namespace SunSeeker.Tests.Unit.Services;

// ============================================================================
// UNIT TESTS for BookingService
//
// These tests demonstrate:
//   - Mocking multiple dependencies (3 repositories)
//   - Testing happy paths AND failure scenarios
//   - Testing domain business rules via the service
//   - [Theory] with [InlineData] for parameterised tests
//
// Tester's Insight: Think of each test as a row in your test case spreadsheet.
// The [Theory] tests are literally parameterised test cases!
// ============================================================================

public class BookingServiceTests
{
    private readonly Mock<IBookingRepository> _mockBookingRepo;
    private readonly Mock<IDestinationRepository> _mockDestRepo;
    private readonly Mock<ICustomerRepository> _mockCustomerRepo;
    private readonly BookingService _service;

    public BookingServiceTests()
    {
        _mockBookingRepo = new Mock<IBookingRepository>();
        _mockDestRepo = new Mock<IDestinationRepository>();
        _mockCustomerRepo = new Mock<ICustomerRepository>();

        _service = new BookingService(
            _mockBookingRepo.Object,
            _mockDestRepo.Object,
            _mockCustomerRepo.Object);
    }

    private static Destination CreateTestDestination(decimal price = 100m, int maxGuests = 4)
    {
        var dest = Destination.Create("Test Beach", "Greece", "Lovely", price, maxGuests, AccommodationType.Hotel, 4);
        // Use reflection to set Id for testing (normally EF Core sets this)
        typeof(Destination).GetProperty("Id")!.SetValue(dest, 1);
        return dest;
    }

    private static Customer CreateTestCustomer()
    {
        var customer = Customer.Create("Jane", "Smith", "jane@test.com", "07700123456");
        typeof(Customer).GetProperty("Id")!.SetValue(customer, 1);
        return customer;
    }

    // ======================================================
    // CreateAsync — Happy Path
    // ======================================================

    [Fact]
    public async Task CreateAsync_WithValidData_ShouldCreateBooking()
    {
        // Arrange
        var destination = CreateTestDestination(150m);
        var customer = CreateTestCustomer();

        _mockDestRepo.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(destination);
        _mockCustomerRepo.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(customer);

        var request = new CreateBookingRequest
        {
            DestinationId = 1,
            CustomerId = 1,
            CheckIn = DateTime.UtcNow.AddDays(30),
            CheckOut = DateTime.UtcNow.AddDays(37),
            NumberOfGuests = 2
        };

        // Act
        var result = await _service.CreateAsync(request);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Test Beach", result.DestinationName);
        Assert.Equal("Jane Smith", result.CustomerName);
        Assert.Equal(7, result.Nights);
        Assert.Equal(2, result.NumberOfGuests);
        Assert.Equal("Confirmed", result.Status);  // Auto-confirmed
        Assert.True(result.TotalCost > 0);

        // Verify repository was called
        _mockBookingRepo.Verify(r => r.AddAsync(It.IsAny<Booking>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    // ======================================================
    // CreateAsync — Validation failures
    // ======================================================

    [Fact]
    public async Task CreateAsync_WhenDestinationNotFound_ShouldThrowNotFoundException()
    {
        // Arrange
        _mockDestRepo.Setup(r => r.GetByIdAsync(999, It.IsAny<CancellationToken>())).ReturnsAsync((Destination?)null);

        var request = new CreateBookingRequest
        {
            DestinationId = 999, CustomerId = 1,
            CheckIn = DateTime.UtcNow.AddDays(30), CheckOut = DateTime.UtcNow.AddDays(37),
            NumberOfGuests = 2
        };

        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(() => _service.CreateAsync(request));
    }

    [Fact]
    public async Task CreateAsync_WhenCustomerNotFound_ShouldThrowNotFoundException()
    {
        // Arrange
        var destination = CreateTestDestination();
        _mockDestRepo.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(destination);
        _mockCustomerRepo.Setup(r => r.GetByIdAsync(999, It.IsAny<CancellationToken>())).ReturnsAsync((Customer?)null);

        var request = new CreateBookingRequest
        {
            DestinationId = 1, CustomerId = 999,
            CheckIn = DateTime.UtcNow.AddDays(30), CheckOut = DateTime.UtcNow.AddDays(37),
            NumberOfGuests = 2
        };

        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(() => _service.CreateAsync(request));
    }

    [Fact]
    public async Task CreateAsync_WhenTooManyGuests_ShouldThrowArgumentOutOfRange()
    {
        // Arrange — destination allows 4 guests max
        var destination = CreateTestDestination(maxGuests: 4);
        var customer = CreateTestCustomer();

        _mockDestRepo.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(destination);
        _mockCustomerRepo.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(customer);

        var request = new CreateBookingRequest
        {
            DestinationId = 1, CustomerId = 1,
            CheckIn = DateTime.UtcNow.AddDays(30), CheckOut = DateTime.UtcNow.AddDays(37),
            NumberOfGuests = 10  // Exceeds max!
        };

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => _service.CreateAsync(request));
    }

    [Fact]
    public async Task CreateAsync_WhenCheckOutBeforeCheckIn_ShouldThrowArgumentException()
    {
        var destination = CreateTestDestination();
        var customer = CreateTestCustomer();

        _mockDestRepo.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(destination);
        _mockCustomerRepo.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(customer);

        var request = new CreateBookingRequest
        {
            DestinationId = 1, CustomerId = 1,
            CheckIn = DateTime.UtcNow.AddDays(37),
            CheckOut = DateTime.UtcNow.AddDays(30),  // Before check-in!
            NumberOfGuests = 2
        };

        await Assert.ThrowsAsync<ArgumentException>(() => _service.CreateAsync(request));
    }

    // ======================================================
    // CancelAsync tests
    // ======================================================

    [Fact]
    public async Task CancelAsync_WhenBookingExistsAndNotTooLate_ShouldCancel()
    {
        // Arrange — create a confirmed booking with check-in far in the future
        var destination = CreateTestDestination();
        var customer = CreateTestCustomer();
        var booking = Booking.Create(destination, customer, DateTime.UtcNow.AddDays(30), DateTime.UtcNow.AddDays(37), 2);
        booking.Confirm();

        _mockBookingRepo.Setup(r => r.GetByReferenceAsync(booking.BookingReference, It.IsAny<CancellationToken>()))
            .ReturnsAsync(booking);

        // Act
        var result = await _service.CancelAsync(booking.BookingReference);

        // Assert
        Assert.Equal("Cancelled", result.Status);
    }
}
