using Microsoft.EntityFrameworkCore;
using SunSeeker.Domain.Entities;
using SunSeeker.Domain.Enums;

namespace SunSeeker.Infrastructure.Data;

// ============================================================================
// BEST PRACTICE: The DbContext is configured here in Infrastructure, not in
// the Domain or Application layers. The domain entities are "persistence
// ignorant" — they don't know they're being saved to a database.
//
// We configure EF Core using the Fluent API in OnModelCreating rather than
// cluttering our domain entities with [Column] or [Table] attributes.
//
// We also seed sample data here so the app has something to show on first run.
// ============================================================================

public class SunSeekerDbContext : DbContext
{
    public SunSeekerDbContext(DbContextOptions<SunSeekerDbContext> options) : base(options) { }

    public DbSet<Destination> Destinations => Set<Destination>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Booking> Bookings => Set<Booking>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // ---- Destination configuration ----
        modelBuilder.Entity<Destination>(entity =>
        {
            entity.HasKey(d => d.Id);
            entity.Property(d => d.Name).IsRequired().HasMaxLength(100);
            entity.Property(d => d.Country).IsRequired().HasMaxLength(100);
            entity.Property(d => d.Description).HasMaxLength(500);
            entity.Property(d => d.PricePerNight).HasPrecision(18, 2);
            entity.Property(d => d.ImageUrl).HasMaxLength(500);

            // BEST PRACTICE: Store enum as string for readability in the database
            entity.Property(d => d.Type).HasConversion<string>();

            entity.HasMany(d => d.Bookings)
                  .WithOne(b => b.Destination)
                  .HasForeignKey(b => b.DestinationId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // ---- Customer configuration ----
        modelBuilder.Entity<Customer>(entity =>
        {
            entity.HasKey(c => c.Id);
            entity.Property(c => c.FirstName).IsRequired().HasMaxLength(50);
            entity.Property(c => c.LastName).IsRequired().HasMaxLength(50);
            entity.Property(c => c.Email).IsRequired().HasMaxLength(200);
            entity.HasIndex(c => c.Email).IsUnique();
            entity.Property(c => c.Tier).HasConversion<string>();

            entity.HasMany(c => c.Bookings)
                  .WithOne(b => b.Customer)
                  .HasForeignKey(b => b.CustomerId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // ---- Booking configuration ----
        modelBuilder.Entity<Booking>(entity =>
        {
            entity.HasKey(b => b.Id);
            entity.Property(b => b.BookingReference).IsRequired().HasMaxLength(20);
            entity.HasIndex(b => b.BookingReference).IsUnique();
            entity.Property(b => b.SubTotal).HasPrecision(18, 2);
            entity.Property(b => b.Discount).HasPrecision(18, 2);
            entity.Property(b => b.Tax).HasPrecision(18, 2);
            entity.Property(b => b.TotalCost).HasPrecision(18, 2);
            entity.Property(b => b.Status).HasConversion<string>();
        });

        // ---- Seed data ----
        SeedData(modelBuilder);
    }

    private static void SeedData(ModelBuilder modelBuilder)
    {
        // Sample destinations
        modelBuilder.Entity<Destination>().HasData(
            CreateSeedDestination(1, "Santorini Sunset Villa", "Greece",
                "Sun-drenched villa overlooking the caldera with stunning sunset views.",
                189.99m, 4, AccommodationType.Villa, 5,
                "https://images.unsplash.com/photo-1613395877344-13d4a8e0d49e?w=400"),

            CreateSeedDestination(2, "Ubud Jungle Retreat", "Indonesia",
                "Peaceful retreat surrounded by lush jungle and rice terraces.",
                120.50m, 2, AccommodationType.Resort, 4,
                "https://images.unsplash.com/photo-1537996194471-e657df975ab4?w=400"),

            CreateSeedDestination(3, "Barcelona City Hotel", "Spain",
                "Boutique hotel in the Gothic Quarter, steps from Las Ramblas.",
                155.00m, 3, AccommodationType.Hotel, 4,
                "https://images.unsplash.com/photo-1583422409516-2895a77efded?w=400"),

            CreateSeedDestination(4, "Tokyo Capsule Experience", "Japan",
                "Modern capsule hotel in Shinjuku with rooftop bar and city views.",
                85.00m, 1, AccommodationType.Hotel, 3,
                "https://images.unsplash.com/photo-1540959733332-eab4deabeeaf?w=400"),

            CreateSeedDestination(5, "Reykjavik Northern Lights Lodge", "Iceland",
                "Cosy lodge with glass ceilings for aurora borealis viewing.",
                210.00m, 2, AccommodationType.Villa, 5,
                "https://images.unsplash.com/photo-1504893524553-b855bce32c67?w=400"),

            CreateSeedDestination(6, "Amalfi Coast Apartment", "Italy",
                "Cliffside apartment with panoramic views of the Mediterranean.",
                175.50m, 4, AccommodationType.Apartment, 4,
                "https://images.unsplash.com/photo-1534308983496-4fabb1a015ee?w=400"),

            CreateSeedDestination(7, "Marrakech Riad", "Morocco",
                "Traditional riad in the medina with courtyard pool and rooftop terrace.",
                95.00m, 6, AccommodationType.Hotel, 4,
                "https://images.unsplash.com/photo-1489749798305-4fea3ae63d43?w=400"),

            CreateSeedDestination(8, "Maldives Overwater Bungalow", "Maldives",
                "Luxury overwater bungalow with direct lagoon access and glass floor.",
                450.00m, 2, AccommodationType.Resort, 5,
                "https://images.unsplash.com/photo-1514282401047-d79a71a590e8?w=400"),

            CreateSeedDestination(9, "Swiss Alps Chalet", "Switzerland",
                "Wooden chalet in Zermatt with Matterhorn views and ski-in access.",
                320.00m, 8, AccommodationType.Villa, 5,
                "https://images.unsplash.com/photo-1520250497591-112f2f40a3f4?w=400"),

            CreateSeedDestination(10, "Lisbon Hostel", "Portugal",
                "Social hostel in Alfama with free walking tours and rooftop bar.",
                35.00m, 1, AccommodationType.Hostel, 3,
                "https://images.unsplash.com/photo-1585208798174-6cedd86e019a?w=400")
        );

        // Sample customers
        modelBuilder.Entity<Customer>().HasData(
            CreateSeedCustomer(1, "Emma", "Wilson", "emma.wilson@email.com", "+44 7700 900001", 150, LoyaltyTier.Silver),
            CreateSeedCustomer(2, "James", "Chen", "james.chen@email.com", "+44 7700 900002", 520, LoyaltyTier.Gold),
            CreateSeedCustomer(3, "Sofia", "Rodriguez", "sofia.rodriguez@email.com", "+44 7700 900003", 30, LoyaltyTier.Bronze)
        );
    }

    // Helper to create seed Destination (EF Core seed data needs anonymous objects
    // because it can't call the factory method — no constructor access for seeding)
    private static object CreateSeedDestination(
        int id, string name, string country, string description,
        decimal price, int maxGuests, AccommodationType type, int starRating, string imageUrl)
    {
        return new
        {
            Id = id,
            Name = name,
            Country = country,
            Description = description,
            PricePerNight = price,
            MaxGuests = maxGuests,
            Type = type,
            StarRating = starRating,
            IsAvailable = true,
            ImageUrl = imageUrl,
            CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            UpdatedAt = (DateTime?)null
        };
    }

    private static object CreateSeedCustomer(
        int id, string first, string last, string email, string phone,
        int points, LoyaltyTier tier)
    {
        return new
        {
            Id = id,
            FirstName = first,
            LastName = last,
            Email = email,
            Phone = phone,
            LoyaltyPoints = points,
            Tier = tier,
            CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
        };
    }
}
