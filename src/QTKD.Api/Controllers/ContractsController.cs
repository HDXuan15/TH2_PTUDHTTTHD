using Microsoft.AspNetCore.Mvc;
using QTKD.Core.DTOs;
using QTKD.Core.Services;

namespace QTKD.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ContractsController : ControllerBase
{
    private readonly IContractService _contractService;

    public ContractsController(IContractService contractService)
    {
        _contractService = contractService;
    }

    /// <summary>
    /// Lấy danh sách toàn bộ hợp đồng
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ContractResponseDto>>> GetContracts()
    {
        var contracts = await _contractService.GetAllContractsAsync();
        return Ok(contracts);
    }

    /// <summary>
    /// Lấy chi tiết hợp đồng theo Id
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<ContractResponseDto>> GetContractById(int id)
    {
        var contract = await _contractService.GetContractByIdAsync(id);
        if (contract == null)
        {
            return NotFound(new { message = $"Không tìm thấy hợp đồng với Id = {id}" });
        }
        return Ok(contract);
    }

    /// <summary>
    /// Tạo hợp đồng mới (Luôn ở trạng thái Draft)
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<ApiResponse<ContractResponseDto>>> CreateContract([FromBody] CreateContractDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var result = await _contractService.CreateContractAsync(dto);
        if (!result.Success)
        {
            return BadRequest(result);
        }

        return CreatedAtAction(nameof(GetContractById), new { id = result.Data!.Id }, result);
    }

    /// <summary>
    /// Cập nhật thông tin hợp đồng - Kiểm soát quy tắc CTR-01
    /// (Chỉ cho phép sửa khi hợp đồng ở Draft hoặc RevisionRequested)
    /// </summary>
    [HttpPut("{id}")]
    public async Task<ActionResult<ApiResponse<ContractResponseDto>>> UpdateContract(int id, [FromBody] UpdateContractDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var result = await _contractService.UpdateContractAsync(id, dto);
        if (!result.Success)
        {
            if (result.ErrorCode == "NOT_FOUND") return NotFound(result);
            // Vi phạm CTR-01 trả về HTTP 400 Bad Request kèm mã lỗi CTR-01
            return BadRequest(result);
        }

        return Ok(result);
    }

    /// <summary>
    /// Gửi trình duyệt hợp đồng (US03) - Kiểm soát quy tắc CTR-02, CTR-03 và xử lý gửi lặp
    /// </summary>
    [HttpPost("{id}/submit")]
    public async Task<ActionResult<ApiResponse<ContractResponseDto>>> SubmitContract(int id)
    {
        var result = await _contractService.SubmitContractAsync(id);
        if (!result.Success)
        {
            if (result.ErrorCode == "NOT_FOUND") return NotFound(result);
            if (result.ErrorCode == "ALREADY_SUBMITTED") return Conflict(result);
            // Vi phạm CTR-02 trả về HTTP 400 Bad Request kèm thông báo chi tiết
            return BadRequest(result);
        }

        return Ok(result);
    }

    /// <summary>
    /// Thay đổi trạng thái hợp đồng - Kiểm soát quy tắc CTR-03
    /// (Cấm chuyển trạng thái trực tiếp từ Draft sang Approved)
    /// </summary>
    [HttpPut("{id}/status")]
    public async Task<ActionResult<ApiResponse<ContractResponseDto>>> ChangeStatus(int id, [FromQuery] string targetStatus)
    {
        var result = await _contractService.ChangeStatusAsync(id, targetStatus);
        if (!result.Success)
        {
            if (result.ErrorCode == "NOT_FOUND") return NotFound(result);
            // Vi phạm CTR-03 trả về HTTP 400 Bad Request
            return BadRequest(result);
        }

        return Ok(result);
    }
}
