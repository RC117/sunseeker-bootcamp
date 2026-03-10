namespace SunSeeker.Domain.Exceptions;

// ============================================================================
// BEST PRACTICE: Custom exceptions give you precise error handling.
// Instead of catching a generic Exception, callers can catch specific types
// and respond appropriately.
//
// Tester's Insight: Custom exceptions map directly to test scenarios.
// Each exception type = a specific failure mode you can assert on.
// ============================================================================

/// <summary>
/// Base exception for all booking-related errors.
/// </summary>
public class BookingException : Exception
{
    public string? BookingReference { get; }

    public BookingException(string message) : base(message) { }

    public BookingException(string message, string bookingReference)
        : base(message)
    {
        BookingReference = bookingReference;
    }
}

/// <summary>
/// Thrown when a destination is fully booked for the requested dates.
/// </summary>
public class DestinationFullException : BookingException
{
    public DestinationFullException(string destinationName, DateTime checkIn, DateTime checkOut)
        : base($"'{destinationName}' has no availability from {checkIn:dd MMM yyyy} to {checkOut:dd MMM yyyy}.") { }
}

/// <summary>
/// Thrown when a booking cancellation is attempted too close to check-in.
/// </summary>
public class CancellationDeadlineException : BookingException
{
    public CancellationDeadlineException(string bookingReference)
        : base($"Booking {bookingReference} cannot be cancelled within 48 hours of check-in.", bookingReference) { }
}

/// <summary>
/// Thrown when an entity is not found.
/// </summary>
public class NotFoundException : Exception
{
    public NotFoundException(string entityName, object id)
        : base($"{entityName} with ID '{id}' was not found.") { }
}
