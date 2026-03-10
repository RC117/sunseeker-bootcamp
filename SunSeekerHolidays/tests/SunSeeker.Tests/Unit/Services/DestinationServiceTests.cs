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
// UNIT TESTS for DestinationService
//
// BEST PRACTICE: Unit tests follow Arrange-Act-Assert (AAA) pattern.
// Each test is independent and tests ONE thing.
//
// We use Moq to create fake repositories. The service thinks it's talking
// to a real database, but it's actually talking to our mock objects.
// This makes tests FAST (no database) and ISOLATED (no side effects).
//
// Naming convention: MethodName_Scenario_ExpectedResult
//
// Tester's Insight: Notice how each test method reads like a test case
// from a test plan? That's intentional! Your testing skills translate directly.
// ============================================================================

public class DestinationServiceTests
{
    // ---- Shared test setup ----
    private readonly Mock<IDestinationRepository> _mockRepo;
    private readonly DestinationService _service;

    public DestinationServiceTests()
    {
        // Create a mock repository — this is our fake database
        _mockRepo = new Mock<IDestinationRepository>();

        // Inject the mock into the service (Dependency Injection in action!)
        _service = new DestinationService(_mockRepo.Object);
    }

    // ---- Helper method to create test destinations ----
    private static Destination CreateTestDestination(
        string name = "Test Beach",
        string country = "TestLand",
        decimal price = 150m,
        int maxGuests = 4,
        AccommodationType type = AccommodationType.Hotel,
        int stars = 4)
    {
        return Destination.Create(name, country, "A lovely test destination", price, maxGuests, type, stars);
    }

    // ======================================================
    // GetByIdAsync tests
    // ======================================================

    [Fact]
    public async Task GetByIdAsync_WhenDestinationExists_ShouldReturnResponse()
    {
        // Arrange — set up the mock to return a destination
        var destination = CreateTestDestination();
        _mockRepo
            .Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(destination);

        // Act — call the method under test
        var result = await _service.GetByIdAsync(1);

        // Assert — verify the result
        Assert.NotNull(result);
        Assert.Equal("Test Beach", result.Name);
        Assert.Equal("TestLand", result.Country);
        Assert.Equal(150m, result.PricePerNight);
    }

    [Fact]
    public async Task GetByIdAsync_WhenDestinationDoesNotExist_ShouldReturnNull()
    {
        // Arrange
        _mockRepo
            .Setup(r => r.GetByIdAsync(999, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Destination?)null);

        // Act
        var result = await _service.GetByIdAsync(999);

        // Assert
        Assert.Null(result);
    }

    // ======================================================
    // GetAllAsync tests
    // ======================================================

    [Fact]
    public async Task GetAllAsync_ShouldReturnAllDestinations()
    {
        // Arrange
        var destinations = new List<Destination>
        {
            CreateTestDestination("Beach Resort", "Greece", 200m),
            CreateTestDestination("City Hotel", "Spain", 100m),
            CreateTestDestination("Mountain Lodge", "Switzerland", 300m)
        };

        _mockRepo
            .Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(destinations);

        // Act
        var results = await _service.GetAllAsync();

        // Assert
        Assert.Equal(3, results.Count);
    }

    [Fact]
    public async Task GetAllAsync_WhenNoDestinations_ShouldReturnEmptyList()
    {
        // Arrange
        _mockRepo
            .Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Destination>());

        // Act
        var results = await _service.GetAllAsync();

        // Assert
        Assert.Empty(results);
    }

    // ======================================================
    // CreateAsync tests
    // ======================================================

    [Fact]
    public async Task CreateAsync_WithValidData_ShouldCreateAndReturnDestination()
    {
        // Arrange
        var request = new CreateDestinationRequest
        {
            Name = "New Paradise",
            Country = "Maldives",
            Description = "Overwater bungalows",
            PricePerNight = 450m,
            MaxGuests = 2,
            Type = AccommodationType.Resort,
            StarRating = 5
        };

        // Setup mock to accept any destination save
        _mockRepo.Setup(r => r.AddAsync(It.IsAny<Destination>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _service.CreateAsync(request);

        // Assert
        Assert.Equal("New Paradise", result.Name);
        Assert.Equal("Maldives", result.Country);
        Assert.Equal(450m, result.PricePerNight);
        Assert.True(result.IsAvailable);

        // Verify the repository was called exactly once
        _mockRepo.Verify(r => r.AddAsync(It.IsAny<Destination>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    // ======================================================
    // UpdateAsync tests
    // ======================================================

    [Fact]
    public async Task UpdateAsync_WhenDestinationExists_ShouldUpdateAndReturn()
    {
        // Arrange
        var destination = CreateTestDestination();
        _mockRepo
            .Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(destination);

        var updateRequest = new UpdateDestinationRequest { PricePerNight = 250m };

        // Act
        var result = await _service.UpdateAsync(1, updateRequest);

        // Assert
        Assert.Equal(250m, result.PricePerNight);
        _mockRepo.Verify(r => r.UpdateAsync(It.IsAny<Destination>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_WhenDestinationDoesNotExist_ShouldThrowNotFoundException()
    {
        // Arrange
        _mockRepo
            .Setup(r => r.GetByIdAsync(999, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Destination?)null);

        var updateRequest = new UpdateDestinationRequest { Name = "Updated" };

        // Act & Assert — verify the right exception is thrown
        await Assert.ThrowsAsync<NotFoundException>(
            () => _service.UpdateAsync(999, updateRequest));
    }
}
