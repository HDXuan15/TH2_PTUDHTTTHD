using Microsoft.AspNetCore.Mvc;
using QTKD.Core.DTOs;
using QTKD.Core.Services;

namespace QTKD.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PriceListsController : ControllerBase
{
    private readonly IPriceListService _priceListService;

    public PriceListsController(IPriceListService priceListService)
    {
        _priceListService = priceListService;
    }

    /// <summary>
    /// Lấy danh sách toàn bộ bảng giá và các mục giá
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<PriceListResponseDto>>> GetPriceLists()
    {
        var priceLists = await _priceListService.GetAllPriceListsAsync();
        return Ok(priceLists);
    }

    /// <summary>
    /// Lấy chi tiết bảng giá theo Id
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<PriceListResponseDto>> GetPriceListById(int id)
    {
        var priceList = await _priceListService.GetPriceListByIdAsync(id);
        if (priceList == null)
        {
            return NotFound(new { message = $"Không tìm thấy bảng giá với Id = {id}" });
        }
        return Ok(priceList);
    }

    /// <summary>
    /// Tạo mới một bảng giá
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<ApiResponse<PriceListResponseDto>>> CreatePriceList([FromBody] CreatePriceListDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var result = await _priceListService.CreatePriceListAsync(dto);
        if (!result.Success)
        {
            return BadRequest(result);
        }

        return CreatedAtAction(nameof(GetPriceListById), new { id = result.Data!.Id }, result);
    }

    /// <summary>
    /// Thêm mục giá (PriceItem) vào bảng giá
    /// </summary>
    [HttpPost("{id}/items")]
    public async Task<ActionResult<ApiResponse<PriceItemResponseDto>>> AddPriceItem(int id, [FromBody] CreatePriceItemDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var result = await _priceListService.AddPriceItemAsync(id, dto);
        if (!result.Success)
        {
            if (result.ErrorCode == "NOT_FOUND") return NotFound(result);
            return BadRequest(result);
        }

        return CreatedAtAction(nameof(GetPriceListById), new { id }, result);
    }
}
