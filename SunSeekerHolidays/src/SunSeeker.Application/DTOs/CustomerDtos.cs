using System.ComponentModel.DataAnnotations;

namespace SunSeeker.Application.DTOs;

public record CustomerResponse(
    int Id,
    string FirstName,
    string LastName,
    string FullName,
    string Email,
    string Phone,
    int LoyaltyPoints,
    string LoyaltyTier,
    DateTime CreatedAt);

public record CreateCustomerRequest
{
    [Required, StringLength(50, MinimumLength = 1)]
    public required string FirstName { get; init; }

    [Required, StringLength(50, MinimumLength = 1)]
    public required string LastName { get; init; }

    [Required, EmailAddress, StringLength(200)]
    public required string Email { get; init; }

    [Phone, StringLength(20)]
    public string Phone { get; init; } = string.Empty;
}
