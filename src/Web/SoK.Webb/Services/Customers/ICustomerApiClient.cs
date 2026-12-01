using SoK.Webb.Services.Customers.DTOs;

namespace SoK.Webb.Services.Customers;

public interface ICustomerApiClient
{
    Task<CustomerResponseDto> CreateCustomerAsync(
        CreateCustomerRequest request,
        CancellationToken cancellationToken = default);
    
    Task DeleteCustomerAsync(
        Guid customerId,
        CancellationToken cancellationToken = default);

    Task<CustomerResponseDto?> GetByIdAsync(
        Guid customerId,
        CancellationToken cancellationToken = default);

    Task<List<CustomerResponseDto>> GetAllAsync(
        CancellationToken cancellationToken = default);
}