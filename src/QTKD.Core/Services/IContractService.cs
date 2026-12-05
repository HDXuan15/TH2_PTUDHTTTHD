using QTKD.Core.DTOs;

namespace QTKD.Core.Services;

public interface IContractService
{
    Task<IEnumerable<ContractResponseDto>> GetAllContractsAsync();
    Task<ContractResponseDto?> GetContractByIdAsync(int id);
    Task<ApiResponse<ContractResponseDto>> CreateContractAsync(CreateContractDto dto);
    Task<ApiResponse<ContractResponseDto>> UpdateContractAsync(int id, UpdateContractDto dto);
    Task<ApiResponse<ContractResponseDto>> SubmitContractAsync(int id);
    Task<ApiResponse<ContractResponseDto>> ChangeStatusAsync(int id, string targetStatus);
}
