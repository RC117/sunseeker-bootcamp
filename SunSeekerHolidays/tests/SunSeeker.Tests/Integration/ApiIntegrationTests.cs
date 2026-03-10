using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SunSeeker.Application.DTOs;
using SunSeeker.Infrastructure.Data;
using Xunit;

namespace SunSeeker.Tests.Integration;

// ============================================================================
// INTEGRATION TESTS — testing the full API pipeline
//
// WebApplicationFactory creates a real test server with your actual app.
// We replace the database with InMemory so tests are fast and isolated.
//
// These tests verify that the whole pipeline works end-to-end:
//   HTTP Request → Routing → Endpoint → Service → Repository → Response
//
// Tester's Insight: These are like automated API tests using Postman or
// RestAssured, but built right into your codebase and run with every build!
// ============================================================================

public class ApiIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public ApiIntegrationTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureServices(services =>
            {
                // Remove the real database registration
                var descriptor = services.SingleOrDefault(
                    d => d.ServiceType == typeof(DbContextOptions<SunSeekerDbContext>));
                if (descriptor is not null)
                    services.Remove(descriptor);

                // Add in-memory database for testing
                services.AddDbContext<SunSeekerDbContext>(options =>
                    options.UseInMemoryDatabase("TestDb_" + Guid.NewGuid()));
            });
        }).CreateClient();
    }

    // ======================================================
    // Destination endpoint tests
    // ======================================================

    [Fact]
    public async Task GetDestinations_ShouldReturn200()
    {
        var response = await _client.GetAsync("/api/destinations");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GetDestinationById_WhenNotExists_ShouldReturn404()
    {
        var response = await _client.GetAsync("/api/destinations/9999");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task CreateDestination_WithValidData_ShouldReturn201()
    {
        var request = new CreateDestinationRequest
        {
            Name = "Test Paradise",
            Country = "TestLand",
            Description = "A lovely test destination",
            PricePerNight = 199.99m,
            MaxGuests = 4,
            Type = Domain.Enums.AccommodationType.Hotel,
            StarRating = 4
        };

        var response = await _client.PostAsJsonAsync("/api/destinations", request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var created = await response.Content.ReadFromJsonAsync<DestinationResponse>();
        Assert.NotNull(created);
        Assert.Equal("Test Paradise", created.Name);
        Assert.Equal(199.99m, created.PricePerNight);
    }

    // ======================================================
    // Customer endpoint tests
    // ======================================================

    [Fact]
    public async Task CreateCustomer_WithValidData_ShouldReturn201()
    {
        var request = new CreateCustomerRequest
        {
            FirstName = "Test",
            LastName = "User",
            Email = "test@example.com",
            Phone = "07700123456"
        };

        var response = await _client.PostAsJsonAsync("/api/customers", request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    // ======================================================
    // Full booking flow integration test
    // ======================================================

    [Fact]
    public async Task FullBookingFlow_CreateDestination_CreateCustomer_CreateBooking()
    {
        // Step 1: Create a destination
        var destRequest = new CreateDestinationRequest
        {
            Name = "Flow Test Beach",
            Country = "FlowLand",
            Description = "Testing the full flow",
            PricePerNight = 100m,
            MaxGuests = 4,
            Type = Domain.Enums.AccommodationType.Hotel,
            StarRating = 4
        };
        var destResponse = await _client.PostAsJsonAsync("/api/destinations", destRequest);
        var destination = await destResponse.Content.ReadFromJsonAsync<DestinationResponse>();
        Assert.NotNull(destination);

        // Step 2: Create a customer
        var custRequest = new CreateCustomerRequest
        {
            FirstName = "Flow",
            LastName = "Tester",
            Email = "flow@test.com"
        };
        var custResponse = await _client.PostAsJsonAsync("/api/customers", custRequest);
        var customer = await custResponse.Content.ReadFromJsonAsync<CustomerResponse>();
        Assert.NotNull(customer);

        // Step 3: Create a booking
        var bookingRequest = new CreateBookingRequest
        {
            DestinationId = destination.Id,
            CustomerId = customer.Id,
            CheckIn = DateTime.UtcNow.AddDays(30),
            CheckOut = DateTime.UtcNow.AddDays(37),
            NumberOfGuests = 2
        };
        var bookingResponse = await _client.PostAsJsonAsync("/api/bookings", bookingRequest);

        Assert.Equal(HttpStatusCode.Created, bookingResponse.StatusCode);

        var booking = await bookingResponse.Content.ReadFromJsonAsync<BookingResponse>();
        Assert.NotNull(booking);
        Assert.Equal("Flow Test Beach", booking.DestinationName);
        Assert.Equal("Flow Tester", booking.CustomerName);
        Assert.Equal(7, booking.Nights);
        Assert.Equal("Confirmed", booking.Status);
        Assert.True(booking.TotalCost > 0);
    }
}
