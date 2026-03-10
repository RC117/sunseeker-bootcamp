using Microsoft.EntityFrameworkCore;
using SunSeeker.Application.Interfaces;
using SunSeeker.Application.Services;
using SunSeeker.Domain.Interfaces;
using SunSeeker.Infrastructure.Data;
using SunSeeker.Infrastructure.Repositories;

namespace SunSeeker.Api.Extensions;

// ============================================================================
// BEST PRACTICE: Extract DI registration into an extension method.
// This keeps Program.cs clean and groups related registrations together.
//
// The DI container is the "composition root" — the one place in the app
// where concrete classes are mapped to interfaces. Nowhere else in the code
// do you say "new DestinationRepository()". The container handles it.
//
// Tester's Insight: This is where the magic of Dependency Inversion happens.
// In production, IDestinationRepository → DestinationRepository (EF Core).
// In tests, IDestinationRepository → Mock<IDestinationRepository> (fake).
// The service code doesn't change at all!
// ============================================================================

public static class ServiceRegistration
{
    public static IServiceCollection AddSunSeekerServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // ---- Database ----
        // Using SQLite — lightweight, no installation needed, perfect for development.
        // In production, you'd swap this for SQL Server, PostgreSQL, etc.
        services.AddDbContext<SunSeekerDbContext>(options =>
            options.UseSqlite(
                configuration.GetConnectionString("DefaultConnection")
                ?? "Data Source=sunseeker.db"));

        // ---- Repositories (Infrastructure → Domain interfaces) ----
        // Scoped = one instance per HTTP request (perfect for DbContext)
        services.AddScoped<IDestinationRepository, DestinationRepository>();
        services.AddScoped<ICustomerRepository, CustomerRepository>();
        services.AddScoped<IBookingRepository, BookingRepository>();

        // ---- Application Services ----
        services.AddScoped<IDestinationService, DestinationService>();
        services.AddScoped<IBookingService, BookingService>();
        services.AddScoped<ICustomerService, CustomerService>();

        return services;
    }
}
