using SunSeeker.Application.DTOs;
using SunSeeker.Application.Interfaces;
using SunSeeker.Domain.Entities;
using SunSeeker.Domain.Exceptions;
using SunSeeker.Domain.Interfaces;

namespace SunSeeker.Application.Services;

// ============================================================================
// BEST PRACTICE: The service class is thin. It:
//   1. Receives a request DTO
//   2. Validates / loads domain entities via repositories
//   3. Calls domain methods (the entities do the real work)
//   4. Maps results to response DTOs
//   5. Returns the DTO
//
// It does NOT contain business logic — that lives in the entities.
// It does NOT know about HTTP, JSON, or databases — that's for other layers.
//
// SOLID in action:
//   S — This service only handles Destination use cases
//   O — New features = new methods, not modifying existing ones
//   D — Depends on IDestinationRepository (interface), not EF DbContext
// ============================================================================

public class DestinationService : IDestinationService
{
    private readonly IDestinationRepository _repository;

    // BEST PRACTICE: Constructor injection — dependencies are explicit and testable.
    // In tests, you can pass a mock/fake repository.
    public DestinationService(IDestinationRepository repository)
    {
        _repository = repository;
    }

    public async Task<DestinationResponse?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var destination = await _repository.GetByIdAsync(id, ct);
        return destination is null ? null : MapToResponse(destination);
    }

    public async Task<IReadOnlyList<DestinationSummaryResponse>> GetAllAsync(CancellationToken ct = default)
    {
        var destinations = await _repository.GetAllAsync(ct);
        return destinations.Select(MapToSummary).ToList();
    }

    public async Task<IReadOnlyList<DestinationSummaryResponse>> SearchAsync(
        DestinationSearchRequest request, CancellationToken ct = default)
    {
        var destinations = await _repository.SearchAsync(
            request.Keyword,
            request.MinPrice,
            request.MaxPrice,
            request.Type,
            request.MinStarRating,
            ct);

        return destinations.Select(MapToSummary).ToList();
    }

    public async Task<DestinationResponse> CreateAsync(
        CreateDestinationRequest request, CancellationToken ct = default)
    {
        // Domain entity handles validation via its factory method
        var destination = Destination.Create(
            request.Name,
            request.Country,
            request.Description,
            request.PricePerNight,
            request.MaxGuests,
            request.Type,
            request.StarRating,
            request.ImageUrl);

        await _repository.AddAsync(destination, ct);

        return MapToResponse(destination);
    }

    public async Task<DestinationResponse> UpdateAsync(
        int id, UpdateDestinationRequest request, CancellationToken ct = default)
    {
        var destination = await _repository.GetByIdAsync(id, ct)
            ?? throw new NotFoundException(nameof(Destination), id);

        // Domain entity handles validation internally
        destination.Update(
            request.Name,
            request.Country,
            request.Description,
            request.PricePerNight,
            request.MaxGuests,
            request.StarRating);

        await _repository.UpdateAsync(destination, ct);

        return MapToResponse(destination);
    }

    // ---- Mapping methods ----
    // BEST PRACTICE: Keep mapping logic in the service layer.
    // Some teams use AutoMapper, but explicit mapping is clearer for learning.

    private static DestinationResponse MapToResponse(Destination d) => new(
        d.Id,
        d.Name,
        d.Country,
        d.Description,
        d.PricePerNight,
        d.MaxGuests,
        d.Type.ToString(),
        d.StarRating,
        d.IsAvailable,
        d.ImageUrl);

    private static DestinationSummaryResponse MapToSummary(Destination d) => new(
        d.Id,
        d.Name,
        d.Country,
        d.PricePerNight,
        d.Type.ToString(),
        d.StarRating,
        d.IsAvailable);
}
