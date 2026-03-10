using SunSeeker.Application.DTOs;

namespace SunSeeker.Application.Interfaces;

public interface ICustomerService
{
    Task<CustomerResponse?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyList<CustomerResponse>> GetAllAsync(CancellationToken ct = default);
    Task<CustomerResponse> CreateAsync(CreateCustomerRequest request, CancellationToken ct = default);
}
