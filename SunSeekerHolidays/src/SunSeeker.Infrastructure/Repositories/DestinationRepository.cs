using Microsoft.EntityFrameworkCore;
using SunSeeker.Domain.Entities;
using SunSeeker.Domain.Enums;
using SunSeeker.Domain.Interfaces;
using SunSeeker.Infrastructure.Data;

namespace SunSeeker.Infrastructure.Repositories;

// ============================================================================
// BEST PRACTICE: The repository implementation lives in Infrastructure.
// It uses EF Core internally, but the rest of the app only sees the interface.
//
// Tester's Insight: In unit tests, you NEVER use this class. You mock
// IDestinationRepository instead. This class is only tested in integration
// tests (where you use a real database — typically in-memory SQLite).
// ============================================================================

public class DestinationRepository : IDestinationRepository
{
    private readonly SunSeekerDbContext _context;

    public DestinationRepository(SunSeekerDbContext context)
    {
        _context = context;
    }

    public async Task<Destination?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        return await _context.Destinations.FindAsync([id], ct);
    }

    public async Task<IReadOnlyList<Destination>> GetAllAsync(CancellationToken ct = default)
    {
        return await _context.Destinations
            .OrderBy(d => d.Name)
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<Destination>> SearchAsync(
        string? keyword = null,
        decimal? minPrice = null,
        decimal? maxPrice = null,
        AccommodationType? type = null,
        int? minStarRating = null,
        CancellationToken ct = default)
    {
        // BEST PRACTICE: Build the query incrementally using IQueryable.
        // Each condition is only added if the parameter has a value.
        // EF Core translates this into efficient SQL.
        var query = _context.Destinations.AsQueryable();

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            string searchTerm = keyword.ToLower();
            query = query.Where(d =>
                d.Name.ToLower().Contains(searchTerm) ||
                d.Country.ToLower().Contains(searchTerm) ||
                d.Description.ToLower().Contains(searchTerm));
        }

        if (minPrice.HasValue)
            query = query.Where(d => d.PricePerNight >= minPrice.Value);

        if (maxPrice.HasValue)
            query = query.Where(d => d.PricePerNight <= maxPrice.Value);

        if (type.HasValue)
            query = query.Where(d => d.Type == type.Value);

        if (minStarRating.HasValue)
            query = query.Where(d => d.StarRating >= minStarRating.Value);

        return await query
            .OrderBy(d => d.PricePerNight)
            .ToListAsync(ct);
    }

    public async Task AddAsync(Destination destination, CancellationToken ct = default)
    {
        await _context.Destinations.AddAsync(destination, ct);
        await _context.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(Destination destination, CancellationToken ct = default)
    {
        _context.Destinations.Update(destination);
        await _context.SaveChangesAsync(ct);
    }

    public async Task<bool> ExistsAsync(int id, CancellationToken ct = default)
    {
        return await _context.Destinations.AnyAsync(d => d.Id == id, ct);
    }
}
