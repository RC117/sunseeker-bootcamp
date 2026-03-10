using SunSeeker.Domain.Entities;

namespace SunSeeker.Domain.Interfaces;

public interface IBookingRepository
{
    Task<Booking?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<Booking?> GetByReferenceAsync(string reference, CancellationToken ct = default);
    Task<IReadOnlyList<Booking>> GetByCustomerIdAsync(int customerId, CancellationToken ct = default);
    Task<IReadOnlyList<Booking>> GetAllAsync(CancellationToken ct = default);
    Task AddAsync(Booking booking, CancellationToken ct = default);
    Task UpdateAsync(Booking booking, CancellationToken ct = default);
}
