using Microsoft.EntityFrameworkCore;
using QTKD.Core.DTOs;
using QTKD.Core.Entities;
using QTKD.Core.Services;
using QTKD.Infrastructure.Data;

namespace QTKD.Infrastructure.Services;

public class CustomerService : ICustomerService
{
    private readonly QtkdDbContext _context;

    public CustomerService(QtkdDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<CustomerResponseDto>> GetAllCustomersAsync()
    {
        return await _context.Customers
            .AsNoTracking()
            .Select(c => new CustomerResponseDto
            {
                Id = c.Id,
                Name = c.Name,
                Status = c.Status
            })
            .ToListAsync();
    }

    public async Task<CustomerResponseDto?> GetCustomerByIdAsync(int id)
    {
        var customer = await _context.Customers
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id);

        return customer == null ? null : new CustomerResponseDto
        {
            Id = customer.Id,
            Name = customer.Name,
            Status = customer.Status
        };
    }

    public async Task<ApiResponse<CustomerResponseDto>> CreateCustomerAsync(CreateCustomerDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
        {
            return ApiResponse<CustomerResponseDto>.Fail("Tên khách hàng không được để trống.", "VALIDATION_ERROR");
        }

        var customer = new Customer
        {
            Name = dto.Name.Trim(),
            Status = string.IsNullOrWhiteSpace(dto.Status) ? "Active" : dto.Status.Trim()
        };

        _context.Customers.Add(customer);
        await _context.SaveChangesAsync();

        return ApiResponse<CustomerResponseDto>.Ok(
            new CustomerResponseDto { Id = customer.Id, Name = customer.Name, Status = customer.Status },
            "Tạo khách hàng mới thành công.");
    }

    public async Task<ApiResponse<CustomerResponseDto>> UpdateCustomerAsync(int id, UpdateCustomerDto dto)
    {
        var customer = await _context.Customers.FindAsync(id);
        if (customer == null)
        {
            return ApiResponse<CustomerResponseDto>.Fail($"Không tìm thấy khách hàng với Id = {id}.", "NOT_FOUND");
        }

        if (string.IsNullOrWhiteSpace(dto.Name))
        {
            return ApiResponse<CustomerResponseDto>.Fail("Tên khách hàng không được để trống.", "VALIDATION_ERROR");
        }

        customer.Name = dto.Name.Trim();
        customer.Status = dto.Status.Trim();

        await _context.SaveChangesAsync();
        return ApiResponse<CustomerResponseDto>.Ok(
            new CustomerResponseDto { Id = customer.Id, Name = customer.Name, Status = customer.Status },
            "Cập nhật thông tin khách hàng thành công.");
    }
}
