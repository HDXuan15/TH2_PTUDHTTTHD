using Microsoft.EntityFrameworkCore;
using QTKD.Core.DTOs;
using QTKD.Core.Entities;
using QTKD.Core.Services;
using QTKD.Infrastructure.Data;

namespace QTKD.Infrastructure.Services;

public class PriceListService : IPriceListService
{
    private readonly QtkdDbContext _context;

    public PriceListService(QtkdDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<PriceListResponseDto>> GetAllPriceListsAsync()
    {
        return await _context.PriceLists
            .Include(p => p.PriceItems)
            .AsNoTracking()
            .Select(p => new PriceListResponseDto
            {
                Id = p.Id,
                Name = p.Name,
                EffectiveDate = p.EffectiveDate,
                PriceItems = p.PriceItems.Select(item => new PriceItemResponseDto
                {
                    Id = item.Id,
                    PriceListId = item.PriceListId,
                    ServiceCode = item.ServiceCode,
                    UnitPrice = item.UnitPrice
                }).ToList()
            })
            .ToListAsync();
    }

    public async Task<PriceListResponseDto?> GetPriceListByIdAsync(int id)
    {
        var p = await _context.PriceLists
            .Include(p => p.PriceItems)
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id);

        if (p == null) return null;

        return new PriceListResponseDto
        {
            Id = p.Id,
            Name = p.Name,
            EffectiveDate = p.EffectiveDate,
            PriceItems = p.PriceItems.Select(item => new PriceItemResponseDto
            {
                Id = item.Id,
                PriceListId = item.PriceListId,
                ServiceCode = item.ServiceCode,
                UnitPrice = item.UnitPrice
            }).ToList()
        };
    }

    public async Task<ApiResponse<PriceListResponseDto>> CreatePriceListAsync(CreatePriceListDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
        {
            return ApiResponse<PriceListResponseDto>.Fail("Tên bảng giá không được để trống.", "VALIDATION_ERROR");
        }

        var priceList = new PriceList
        {
            Name = dto.Name.Trim(),
            EffectiveDate = DateTime.SpecifyKind(dto.EffectiveDate, DateTimeKind.Utc)
        };

        _context.PriceLists.Add(priceList);
        await _context.SaveChangesAsync();

        return ApiResponse<PriceListResponseDto>.Ok(
            new PriceListResponseDto
            {
                Id = priceList.Id,
                Name = priceList.Name,
                EffectiveDate = priceList.EffectiveDate
            },
            "Tạo bảng giá thành công.");
    }

    public async Task<ApiResponse<PriceItemResponseDto>> AddPriceItemAsync(int priceListId, CreatePriceItemDto dto)
    {
        var priceList = await _context.PriceLists.FindAsync(priceListId);
        if (priceList == null)
        {
            return ApiResponse<PriceItemResponseDto>.Fail($"Không tìm thấy bảng giá với Id = {priceListId}.", "NOT_FOUND");
        }

        // Kiểm tra đơn giá > 0 theo yêu cầu đề bài (Mục 4.2)
        if (dto.UnitPrice <= 0)
        {
            return ApiResponse<PriceItemResponseDto>.Fail("Đơn giá dịch vụ phải lớn hơn 0.", "INVALID_PRICE");
        }

        if (string.IsNullOrWhiteSpace(dto.ServiceCode))
        {
            return ApiResponse<PriceItemResponseDto>.Fail("Mã dịch vụ không được để trống.", "VALIDATION_ERROR");
        }

        var item = new PriceItem
        {
            PriceListId = priceListId,
            ServiceCode = dto.ServiceCode.Trim().ToUpper(),
            UnitPrice = dto.UnitPrice
        };

        _context.PriceItems.Add(item);
        await _context.SaveChangesAsync();

        return ApiResponse<PriceItemResponseDto>.Ok(
            new PriceItemResponseDto
            {
                Id = item.Id,
                PriceListId = item.PriceListId,
                ServiceCode = item.ServiceCode,
                UnitPrice = item.UnitPrice
            },
            "Thêm mục giá vào bảng giá thành công.");
    }
}
