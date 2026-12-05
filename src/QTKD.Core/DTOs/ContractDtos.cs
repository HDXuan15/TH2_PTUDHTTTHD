using System.ComponentModel.DataAnnotations;

namespace QTKD.Core.DTOs;

public class CreateContractDto
{
    [Required(ErrorMessage = "Số hiệu hợp đồng là bắt buộc.")]
    [StringLength(100, ErrorMessage = "Số hợp đồng không được vượt quá 100 ký tự.")]
    public string ContractNo { get; set; } = string.Empty;

    [Required(ErrorMessage = "Mã khách hàng là bắt buộc.")]
    public int CustomerId { get; set; }

    [Required(ErrorMessage = "Ngày bắt đầu là bắt buộc.")]
    public DateTime StartDate { get; set; }

    [Required(ErrorMessage = "Ngày kết thúc là bắt buộc.")]
    public DateTime EndDate { get; set; }

    public string? Description { get; set; }

    public string? AttachmentUrl { get; set; }

    public decimal TotalAmount { get; set; }
}

public class UpdateContractDto
{
    [Required(ErrorMessage = "Ngày bắt đầu là bắt buộc.")]
    public DateTime StartDate { get; set; }

    [Required(ErrorMessage = "Ngày kết thúc là bắt buộc.")]
    public DateTime EndDate { get; set; }

    public string? Description { get; set; }

    public string? AttachmentUrl { get; set; }

    public decimal TotalAmount { get; set; }
}

public class ContractResponseDto
{
    public int Id { get; set; }
    public string ContractNo { get; set; } = string.Empty;
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? AttachmentUrl { get; set; }
    public decimal TotalAmount { get; set; }
}

public class ApiResponse<T>
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public string? ErrorCode { get; set; }
    public T? Data { get; set; }

    public static ApiResponse<T> Ok(T data, string message = "Thành công") =>
        new() { Success = true, Message = message, Data = data };

    public static ApiResponse<T> Fail(string message, string? errorCode = null) =>
        new() { Success = false, Message = message, ErrorCode = errorCode };
}
