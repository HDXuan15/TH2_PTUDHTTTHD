using QTKD.Core.DTOs;

namespace QTKD.Core.Services;

public interface IPriceListService
{
    Task<IEnumerable<PriceListResponseDto>> GetAllPriceListsAsync();
    Task<PriceListResponseDto?> GetPriceListByIdAsync(int id);
    Task<ApiResponse<PriceListResponseDto>> CreatePriceListAsync(CreatePriceListDto dto);
    Task<ApiResponse<PriceItemResponseDto>> AddPriceItemAsync(int priceListId, CreatePriceItemDto dto);
}
