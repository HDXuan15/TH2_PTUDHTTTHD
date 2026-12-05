using Microsoft.EntityFrameworkCore;
using QTKD.Core.Constants;
using QTKD.Core.DTOs;
using QTKD.Core.Entities;
using QTKD.Core.Services;
using QTKD.Infrastructure.Data;

namespace QTKD.Infrastructure.Services;

public class ContractService : IContractService
{
    private readonly QtkdDbContext _context;

    public ContractService(QtkdDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<ContractResponseDto>> GetAllContractsAsync()
    {
        return await _context.Contracts
            .Include(c => c.Customer)
            .AsNoTracking()
            .Select(c => MapToDto(c))
            .ToListAsync();
    }

    public async Task<ContractResponseDto?> GetContractByIdAsync(int id)
    {
        var contract = await _context.Contracts
            .Include(c => c.Customer)
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id);

        return contract == null ? null : MapToDto(contract);
    }

    public async Task<ApiResponse<ContractResponseDto>> CreateContractAsync(CreateContractDto dto)
    {
        // 1. Kiểm tra khách hàng tồn tại
        var customer = await _context.Customers.FindAsync(dto.CustomerId);
        if (customer == null)
        {
            return ApiResponse<ContractResponseDto>.Fail(
                $"Khách hàng với Id = {dto.CustomerId} không tồn tại trong hệ thống.", "CUSTOMER_NOT_FOUND");
        }

        // 2. Kiểm tra ngày hiệu lực
        if (dto.StartDate >= dto.EndDate)
        {
            return ApiResponse<ContractResponseDto>.Fail(
                "Ngày bắt đầu hiệu lực (StartDate) phải trước ngày kết thúc (EndDate).", "INVALID_DATE_RANGE");
        }

        // 3. Kiểm tra trùng số hợp đồng
        var exists = await _context.Contracts.AnyAsync(c => c.ContractNo == dto.ContractNo);
        if (exists)
        {
            return ApiResponse<ContractResponseDto>.Fail(
                $"Số hợp đồng '{dto.ContractNo}' đã tồn tại.", "DUPLICATE_CONTRACT_NO");
        }

        // 4. Tạo hợp đồng - Luôn khởi tạo ở trạng thái Draft
        var contract = new Contract
        {
            ContractNo = dto.ContractNo,
            CustomerId = dto.CustomerId,
            StartDate = DateTime.SpecifyKind(dto.StartDate, DateTimeKind.Utc),
            EndDate = DateTime.SpecifyKind(dto.EndDate, DateTimeKind.Utc),
            Status = ContractStatus.Draft,
            Description = dto.Description,
            AttachmentUrl = dto.AttachmentUrl,
            TotalAmount = dto.TotalAmount
        };

        _context.Contracts.Add(contract);
        await _context.SaveChangesAsync();

        contract.Customer = customer;
        return ApiResponse<ContractResponseDto>.Ok(MapToDto(contract), "Tạo hợp đồng thành công (trạng thái Draft).");
    }

    /// <summary>
    /// Cập nhật hợp đồng - Thực thi quy tắc CTR-01
    /// </summary>
    public async Task<ApiResponse<ContractResponseDto>> UpdateContractAsync(int id, UpdateContractDto dto)
    {
        var contract = await _context.Contracts.Include(c => c.Customer).FirstOrDefaultAsync(c => c.Id == id);
        if (contract == null)
        {
            return ApiResponse<ContractResponseDto>.Fail($"Không tìm thấy hợp đồng với Id = {id}.", "NOT_FOUND");
        }

        // QUY TẮC CTR-01: Chỉ cho sửa hợp đồng ở Draft hoặc Revision Requested
        if (contract.Status != ContractStatus.Draft && contract.Status != ContractStatus.RevisionRequested)
        {
            return ApiResponse<ContractResponseDto>.Fail(
                $"Vi phạm quy tắc CTR-01: Chỉ được phép chỉnh sửa hợp đồng ở trạng thái 'Draft' hoặc 'RevisionRequested'. Trạng thái hiện tại: '{contract.Status}'.",
                "CTR-01");
        }

        // Kiểm tra tính hợp lệ của ngày hiệu lực
        if (dto.StartDate >= dto.EndDate)
        {
            return ApiResponse<ContractResponseDto>.Fail(
                "Ngày bắt đầu hiệu lực (StartDate) phải trước ngày kết thúc (EndDate).", "INVALID_DATE_RANGE");
        }

        // Cập nhật thông tin
        contract.StartDate = DateTime.SpecifyKind(dto.StartDate, DateTimeKind.Utc);
        contract.EndDate = DateTime.SpecifyKind(dto.EndDate, DateTimeKind.Utc);
        contract.Description = dto.Description;
        contract.AttachmentUrl = dto.AttachmentUrl;
        contract.TotalAmount = dto.TotalAmount;

        await _context.SaveChangesAsync();
        return ApiResponse<ContractResponseDto>.Ok(MapToDto(contract), "Cập nhật hợp đồng thành công.");
    }

    /// <summary>
    /// Gửi trình duyệt hợp đồng (US03) - Thực thi quy tắc CTR-02, CTR-03 và tính lũy đẳng (Idempotency)
    /// </summary>
    public async Task<ApiResponse<ContractResponseDto>> SubmitContractAsync(int id)
    {
        var contract = await _context.Contracts.Include(c => c.Customer).FirstOrDefaultAsync(c => c.Id == id);
        if (contract == null)
        {
            return ApiResponse<ContractResponseDto>.Fail($"Không tìm thấy hợp đồng với Id = {id}.", "NOT_FOUND");
        }

        // Xử lý gửi lặp (Idempotency theo Mục 4.3 - Bước 12):
        // Nếu hợp đồng đã ở PendingApproval, trả về thông báo đã gửi duyệt mà không tạo thêm lượt xử lý trùng
        if (contract.Status == ContractStatus.PendingApproval)
        {
            return ApiResponse<ContractResponseDto>.Ok(
                MapToDto(contract), 
                "Hợp đồng này đã được gửi trình duyệt trước đó (trạng thái hiện tại đã là PendingApproval). Không lặp lại xử lý.");
        }

        // QUY TẮC CTR-02: Kiểm tra các điều kiện bắt buộc trước khi gửi duyệt
        // 1. Kiểm tra trạng thái: Phải ở Draft hoặc RevisionRequested
        if (contract.Status != ContractStatus.Draft && contract.Status != ContractStatus.RevisionRequested)
        {
            return ApiResponse<ContractResponseDto>.Fail(
                $"Vi phạm quy tắc CTR-02: Hợp đồng chỉ có thể gửi duyệt khi ở trạng thái 'Draft' hoặc 'RevisionRequested'. Trạng thái hiện tại: '{contract.Status}'.",
                "CTR-02");
        }

        // 2. Kiểm tra Customer hợp lệ
        if (contract.Customer == null || contract.Customer.Status != "Active")
        {
            return ApiResponse<ContractResponseDto>.Fail(
                "Vi phạm quy tắc CTR-02: Khách hàng liên kết không tồn tại hoặc không ở trạng thái Active.",
                "CTR-02");
        }

        // 3. Kiểm tra ngày hiệu lực hợp lệ
        if (contract.StartDate >= contract.EndDate)
        {
            return ApiResponse<ContractResponseDto>.Fail(
                "Vi phạm quy tắc CTR-02: Thời hạn hợp đồng không hợp lệ (StartDate phải nhỏ hơn EndDate).",
                "CTR-02");
        }

        // 4. Kiểm tra nội dung mô tả bắt buộc
        if (string.IsNullOrWhiteSpace(contract.Description))
        {
            return ApiResponse<ContractResponseDto>.Fail(
                "Vi phạm quy tắc CTR-02: Hợp đồng thiếu nội dung mô tả bắt buộc.",
                "CTR-02");
        }

        // 5. Kiểm tra tệp tài liệu đính kèm bắt buộc (theo giả định demo CTR-02)
        if (string.IsNullOrWhiteSpace(contract.AttachmentUrl))
        {
            return ApiResponse<ContractResponseDto>.Fail(
                "Vi phạm quy tắc CTR-02: Hợp đồng thiếu tệp tài liệu đính kèm bắt buộc (AttachmentUrl không được để trống).",
                "CTR-02");
        }

        // QUY TẮC CTR-03: Tuyệt đối không chuyển thẳng Draft sang Approved.
        // Khi hợp lệ, CHỈ chuyển sang trạng thái PendingApproval
        contract.Status = ContractStatus.PendingApproval;

        await _context.SaveChangesAsync();
        return ApiResponse<ContractResponseDto>.Ok(
            MapToDto(contract),
            "Gửi trình duyệt hợp đồng thành công. Trạng thái đã chuyển sang PendingApproval.");
    }

    /// <summary>
    /// Thay đổi trạng thái hợp đồng - Kiểm soát chặt chẽ CTR-03
    /// </summary>
    public async Task<ApiResponse<ContractResponseDto>> ChangeStatusAsync(int id, string targetStatus)
    {
        var contract = await _context.Contracts.Include(c => c.Customer).FirstOrDefaultAsync(c => c.Id == id);
        if (contract == null)
        {
            return ApiResponse<ContractResponseDto>.Fail($"Không tìm thấy hợp đồng với Id = {id}.", "NOT_FOUND");
        }

        // QUY TẮC CTR-03: Cấm chuyển thẳng từ Draft sang Approved
        if (contract.Status == ContractStatus.Draft && targetStatus == ContractStatus.Approved)
        {
            return ApiResponse<ContractResponseDto>.Fail(
                "Vi phạm quy tắc CTR-03: Tuyệt đối không được phép chuyển trạng thái hợp đồng trực tiếp từ 'Draft' sang 'Approved'.",
                "CTR-03");
        }

        contract.Status = targetStatus;
        await _context.SaveChangesAsync();
        return ApiResponse<ContractResponseDto>.Ok(MapToDto(contract), $"Đã cập nhật trạng thái hợp đồng sang {targetStatus}.");
    }

    private static ContractResponseDto MapToDto(Contract c) => new()
    {
        Id = c.Id,
        ContractNo = c.ContractNo,
        CustomerId = c.CustomerId,
        CustomerName = c.Customer?.Name ?? string.Empty,
        StartDate = c.StartDate,
        EndDate = c.EndDate,
        Status = c.Status,
        Description = c.Description,
        AttachmentUrl = c.AttachmentUrl,
        TotalAmount = c.TotalAmount
    };
}
