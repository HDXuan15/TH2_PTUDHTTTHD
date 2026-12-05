using System.ComponentModel.DataAnnotations;

namespace QTKD.Core.DTOs;

public class CreatePriceListDto
{
    [Required(ErrorMessage = "Tên bảng giá là bắt buộc.")]
    [StringLength(255, ErrorMessage = "Tên bảng giá không được vượt quá 255 ký tự.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ngày hiệu lực là bắt buộc.")]
    public DateTime EffectiveDate { get; set; }
}

public class CreatePriceItemDto
{
    [Required(ErrorMessage = "Mã dịch vụ là bắt buộc.")]
    [StringLength(100, ErrorMessage = "Mã dịch vụ không được vượt quá 100 ký tự.")]
    public string ServiceCode { get; set; } = string.Empty;

    [Range(0.01, double.MaxValue, ErrorMessage = "Đơn giá dịch vụ phải lớn hơn 0.")]
    public decimal UnitPrice { get; set; }
}

public class PriceItemResponseDto
{
    public int Id { get; set; }
    public int PriceListId { get; set; }
    public string ServiceCode { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
}

public class PriceListResponseDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime EffectiveDate { get; set; }
    public List<PriceItemResponseDto> PriceItems { get; set; } = new();
}
