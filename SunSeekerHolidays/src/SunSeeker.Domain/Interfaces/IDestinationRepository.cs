using SunSeeker.Domain.Entities;
using SunSeeker.Domain.Enums;

namespace SunSeeker.Domain.Interfaces;

// ============================================================================
// BEST PRACTICE: Repository interfaces live in the DOMAIN layer, not
// Infrastructure. This is Dependency Inversion (the "D" in SOLID):
//
//   Domain defines WHAT it needs (this interface)
//   Infrastructure provides HOW (the EF Core implementation)
//
// The domain never references EF Core, SQL, or any database technology.
//
// Tester's Insight: Because this is an interface, you can create a fake
// implementation for tests that returns whatever data you need. No database!
// ============================================================================

public interface IDestinationRepository
{
    Task<Destination?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyList<Destination>> GetAllAsync(CancellationToken ct = default);
    Task<IReadOnlyList<Destination>> SearchAsync(
        string? keyword = null,
        decimal? minPrice = null,
        decimal? maxPrice = null,
        AccommodationType? type = null,
        int? minStarRating = null,
        CancellationToken ct = default);
    Task AddAsync(Destination destination, CancellationToken ct = default);
    Task UpdateAsync(Destination destination, CancellationToken ct = default);
    Task<bool> ExistsAsync(int id, CancellationToken ct = default);
}
