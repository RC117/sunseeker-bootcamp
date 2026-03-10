using SunSeeker.Application.DTOs;
using SunSeeker.Application.Interfaces;
using SunSeeker.Domain.Entities;
using SunSeeker.Domain.Exceptions;
using SunSeeker.Domain.Interfaces;

namespace SunSeeker.Application.Services;

public class BookingService : IBookingService
{
    private readonly IBookingRepository _bookingRepository;
    private readonly IDestinationRepository _destinationRepository;
    private readonly ICustomerRepository _customerRepository;

    public BookingService(
        IBookingRepository bookingRepository,
        IDestinationRepository destinationRepository,
        ICustomerRepository customerRepository)
    {
        _bookingRepository = bookingRepository;
        _destinationRepository = destinationRepository;
        _customerRepository = customerRepository;
    }

    public async Task<BookingResponse?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var booking = await _bookingRepository.GetByIdAsync(id, ct);
        return booking is null ? null : MapToResponse(booking);
    }

    public async Task<BookingResponse?> GetByReferenceAsync(string reference, CancellationToken ct = default)
    {
        var booking = await _bookingRepository.GetByReferenceAsync(reference, ct);
        return booking is null ? null : MapToResponse(booking);
    }

    public async Task<IReadOnlyList<BookingSummaryResponse>> GetByCustomerIdAsync(
        int customerId, CancellationToken ct = default)
    {
        var bookings = await _bookingRepository.GetByCustomerIdAsync(customerId, ct);
        return bookings.Select(MapToSummary).ToList();
    }

    public async Task<IReadOnlyList<BookingSummaryResponse>> GetAllAsync(CancellationToken ct = default)
    {
        var bookings = await _bookingRepository.GetAllAsync(ct);
        return bookings.Select(MapToSummary).ToList();
    }

    public async Task<BookingResponse> CreateAsync(
        CreateBookingRequest request, CancellationToken ct = default)
    {
        // Load the related entities
        var destination = await _destinationRepository.GetByIdAsync(request.DestinationId, ct)
            ?? throw new NotFoundException(nameof(Destination), request.DestinationId);

        var customer = await _customerRepository.GetByIdAsync(request.CustomerId, ct)
            ?? throw new NotFoundException(nameof(Customer), request.CustomerId);

        // The domain entity handles all business validation and pricing
        var booking = Booking.Create(
            destination,
            customer,
            request.CheckIn,
            request.CheckOut,
            request.NumberOfGuests);

        // Auto-confirm for simplicity (in a real app, might go through payment first)
        booking.Confirm();

        await _bookingRepository.AddAsync(booking, ct);

        // Award loyalty points
        customer.AddLoyaltyPoints(booking.TotalCost);
        await _customerRepository.UpdateAsync(customer, ct);

        return MapToResponse(booking);
    }

    public async Task<BookingResponse> ConfirmAsync(string bookingReference, CancellationToken ct = default)
    {
        var booking = await _bookingRepository.GetByReferenceAsync(bookingReference, ct)
            ?? throw new NotFoundException(nameof(Booking), bookingReference);

        booking.Confirm();
        await _bookingRepository.UpdateAsync(booking, ct);

        return MapToResponse(booking);
    }

    public async Task<BookingResponse> CancelAsync(string bookingReference, CancellationToken ct = default)
    {
        var booking = await _bookingRepository.GetByReferenceAsync(bookingReference, ct)
            ?? throw new NotFoundException(nameof(Booking), bookingReference);

        booking.Cancel();  // Domain entity enforces the 48-hour rule
        await _bookingRepository.UpdateAsync(booking, ct);

        return MapToResponse(booking);
    }

    // ---- Mapping ----

    private static BookingResponse MapToResponse(Booking b) => new(
        b.Id,
        b.BookingReference,
        b.Destination.Name,
        b.Destination.Country,
        b.Customer.FullName,
        b.Customer.Email,
        b.CheckIn,
        b.CheckOut,
        b.Nights,
        b.NumberOfGuests,
        b.SubTotal,
        b.Discount,
        b.Tax,
        b.TotalCost,
        b.Status.ToString(),
        b.CreatedAt,
        b.CancelledAt);

    private static BookingSummaryResponse MapToSummary(Booking b) => new(
        b.Id,
        b.BookingReference,
        b.Destination.Name,
        b.CheckIn,
        b.CheckOut,
        b.NumberOfGuests,
        b.TotalCost,
        b.Status.ToString());
}
