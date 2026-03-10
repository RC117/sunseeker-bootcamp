using SunSeeker.Application.DTOs;

namespace SunSeeker.Application.Interfaces;

public interface IBookingService
{
    Task<BookingResponse?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<BookingResponse?> GetByReferenceAsync(string reference, CancellationToken ct = default);
    Task<IReadOnlyList<BookingSummaryResponse>> GetByCustomerIdAsync(int customerId, CancellationToken ct = default);
    Task<IReadOnlyList<BookingSummaryResponse>> GetAllAsync(CancellationToken ct = default);
    Task<BookingResponse> CreateAsync(CreateBookingRequest request, CancellationToken ct = default);
    Task<BookingResponse> ConfirmAsync(string bookingReference, CancellationToken ct = default);
    Task<BookingResponse> CancelAsync(string bookingReference, CancellationToken ct = default);
}
