using Microsoft.EntityFrameworkCore;
using SunSeeker.Domain.Entities;
using SunSeeker.Domain.Interfaces;
using SunSeeker.Infrastructure.Data;

namespace SunSeeker.Infrastructure.Repositories;

public class BookingRepository : IBookingRepository
{
    private readonly SunSeekerDbContext _context;

    public BookingRepository(SunSeekerDbContext context)
    {
        _context = context;
    }

    public async Task<Booking?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        // BEST PRACTICE: Use .Include() to eager-load related entities.
        // Without this, Destination and Customer would be null.
        return await _context.Bookings
            .Include(b => b.Destination)
            .Include(b => b.Customer)
            .FirstOrDefaultAsync(b => b.Id == id, ct);
    }

    public async Task<Booking?> GetByReferenceAsync(string reference, CancellationToken ct = default)
    {
        return await _context.Bookings
            .Include(b => b.Destination)
            .Include(b => b.Customer)
            .FirstOrDefaultAsync(b => b.BookingReference == reference, ct);
    }

    public async Task<IReadOnlyList<Booking>> GetByCustomerIdAsync(int customerId, CancellationToken ct = default)
    {
        return await _context.Bookings
            .Include(b => b.Destination)
            .Include(b => b.Customer)
            .Where(b => b.CustomerId == customerId)
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<Booking>> GetAllAsync(CancellationToken ct = default)
    {
        return await _context.Bookings
            .Include(b => b.Destination)
            .Include(b => b.Customer)
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync(ct);
    }

    public async Task AddAsync(Booking booking, CancellationToken ct = default)
    {
        await _context.Bookings.AddAsync(booking, ct);
        await _context.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(Booking booking, CancellationToken ct = default)
    {
        _context.Bookings.Update(booking);
        await _context.SaveChangesAsync(ct);
    }
}
