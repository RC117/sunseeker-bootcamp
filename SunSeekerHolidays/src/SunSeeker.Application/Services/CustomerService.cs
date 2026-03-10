using SunSeeker.Application.DTOs;
using SunSeeker.Application.Interfaces;
using SunSeeker.Domain.Entities;
using SunSeeker.Domain.Exceptions;
using SunSeeker.Domain.Interfaces;

namespace SunSeeker.Application.Services;

public class CustomerService : ICustomerService
{
    private readonly ICustomerRepository _repository;

    public CustomerService(ICustomerRepository repository)
    {
        _repository = repository;
    }

    public async Task<CustomerResponse?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var customer = await _repository.GetByIdAsync(id, ct);
        return customer is null ? null : MapToResponse(customer);
    }

    public async Task<IReadOnlyList<CustomerResponse>> GetAllAsync(CancellationToken ct = default)
    {
        var customers = await _repository.GetAllAsync(ct);
        return customers.Select(MapToResponse).ToList();
    }

    public async Task<CustomerResponse> CreateAsync(
        CreateCustomerRequest request, CancellationToken ct = default)
    {
        // Check for duplicate email
        var existing = await _repository.GetByEmailAsync(request.Email, ct);
        if (existing is not null)
            throw new ArgumentException($"A customer with email '{request.Email}' already exists.");

        var customer = Customer.Create(
            request.FirstName,
            request.LastName,
            request.Email,
            request.Phone);

        await _repository.AddAsync(customer, ct);

        return MapToResponse(customer);
    }

    private static CustomerResponse MapToResponse(Customer c) => new(
        c.Id,
        c.FirstName,
        c.LastName,
        c.FullName,
        c.Email,
        c.Phone,
        c.LoyaltyPoints,
        c.Tier.ToString(),
        c.CreatedAt);
}
