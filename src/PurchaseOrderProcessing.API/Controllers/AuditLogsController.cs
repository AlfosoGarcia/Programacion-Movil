using Microsoft.AspNetCore.Mvc;
using PurchaseOrderProcessing.Application.DTOs.Audit;
using PurchaseOrderProcessing.Application.Interfaces;

namespace PurchaseOrderProcessing.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuditLogsController : ControllerBase
{
    private readonly IAuditLogService _service;

    public AuditLogsController(
        IAuditLogService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<
        ActionResult<List<AuditLogResponseDto>>> GetAll()
    {
        var logs = await _service.GetAllAsync();

        return Ok(logs);
    }

    [HttpGet("order/{orderId:int}")]
    public async Task<
        ActionResult<List<AuditLogResponseDto>>>
        GetByOrderId(int orderId)
    {
        var logs =
            await _service.GetByOrderIdAsync(orderId);

        return Ok(logs);
    }
}