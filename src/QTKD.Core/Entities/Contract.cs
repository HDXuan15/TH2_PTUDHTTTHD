using QTKD.Core.Constants;

namespace QTKD.Core.Entities;

public class Contract
{
    public int Id { get; set; }
    public string ContractNo { get; set; } = string.Empty;
    public int CustomerId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string Status { get; set; } = ContractStatus.Draft;

    // Giả định nội dung và tệp tài liệu bắt buộc theo CTR-02
    public string? Description { get; set; }
    public string? AttachmentUrl { get; set; }
    public decimal TotalAmount { get; set; }

    // Navigation property
    public Customer? Customer { get; set; }
}
