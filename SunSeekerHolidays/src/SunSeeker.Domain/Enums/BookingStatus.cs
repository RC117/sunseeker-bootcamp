namespace SunSeeker.Domain.Enums;

// ============================================================================
// BEST PRACTICE: Use enums for fixed sets of values instead of magic strings.
// This prevents typos like "confirmd" vs "confirmed" — the compiler catches it!
//
// As testers, you know how many bugs come from string comparisons. Enums
// eliminate that entire category of defect.
// ============================================================================

public enum BookingStatus
{
    Pending = 0,
    Confirmed = 1,
    Cancelled = 2,
    Completed = 3
}
