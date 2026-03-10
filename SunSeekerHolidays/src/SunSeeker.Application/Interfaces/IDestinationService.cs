using SunSeeker.Application.DTOs;

namespace SunSeeker.Application.Interfaces;

// ============================================================================
// BEST PRACTICE: Service interfaces in the Application layer.
// The API layer depends on these interfaces, not on concrete services.
// This makes the API thin and the services independently testable.
// ============================================================================

public interface IDestinationService
{
    Task<DestinationResponse?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyList<DestinationSummaryResponse>> GetAllAsync(CancellationToken ct = default);
    Task<IReadOnlyList<DestinationSummaryResponse>> SearchAsync(DestinationSearchRequest request, CancellationToken ct = default);
    Task<DestinationResponse> CreateAsync(CreateDestinationRequest request, CancellationToken ct = default);
    Task<DestinationResponse> UpdateAsync(int id, UpdateDestinationRequest request, CancellationToken ct = default);
}
