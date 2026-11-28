using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QTKD.Core.Entities;
using QTKD.Infrastructure.Data;

namespace QTKD.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ContractsController : ControllerBase
{
    private readonly QtkdDbContext _context;

    public ContractsController(QtkdDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Lấy chi tiết hợp đồng theo Id (kèm thông tin khách hàng)
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<Contract>> GetContractById(int id)
    {
        var contract = await _context.Contracts
            .Include(c => c.Customer)
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id);

        if (contract == null)
        {
            return NotFound(new { message = $"Không tìm thấy hợp đồng với Id = {id}" });
        }

        return Ok(contract);
    }
}
