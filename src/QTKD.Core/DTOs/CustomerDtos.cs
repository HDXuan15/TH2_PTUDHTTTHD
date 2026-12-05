using System.ComponentModel.DataAnnotations;

namespace QTKD.Core.DTOs;

public class CreateCustomerDto
{
    [Required(ErrorMessage = "Tên khách hàng là bắt buộc.")]
    [StringLength(255, ErrorMessage = "Tên khách hàng không được vượt quá 255 ký tự.")]
    public string Name { get; set; } = string.Empty;

    public string Status { get; set; } = "Active";
}

public class UpdateCustomerDto
{
    [Required(ErrorMessage = "Tên khách hàng là bắt buộc.")]
    [StringLength(255, ErrorMessage = "Tên khách hàng không được vượt quá 255 ký tự.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Trạng thái khách hàng là bắt buộc.")]
    public string Status { get; set; } = "Active";
}

public class CustomerResponseDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
}
