using QTKD.Core.DTOs;

namespace QTKD.Core.Services;

public interface ICustomerService
{
    Task<IEnumerable<CustomerResponseDto>> GetAllCustomersAsync();
    Task<CustomerResponseDto?> GetCustomerByIdAsync(int id);
    Task<ApiResponse<CustomerResponseDto>> CreateCustomerAsync(CreateCustomerDto dto);
    Task<ApiResponse<CustomerResponseDto>> UpdateCustomerAsync(int id, UpdateCustomerDto dto);
}
