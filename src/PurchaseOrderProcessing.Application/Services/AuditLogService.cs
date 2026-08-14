using PurchaseOrderProcessing.Application.DTOs.Audit;
using PurchaseOrderProcessing.Application.Interfaces;
using PurchaseOrderProcessing.Domain.Entities;

namespace PurchaseOrderProcessing.Application.Services;

public class AuditLogService : IAuditLogService
{
    private readonly IAuditLogRepository _repository;

    public AuditLogService(
        IAuditLogRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<AuditLogResponseDto>> GetAllAsync()
    {
        var logs = await _repository.GetAllAsync();

        return logs
            .Select(MapToResponse)
            .ToList();
    }

    public async Task<List<AuditLogResponseDto>>
        GetByOrderIdAsync(int orderId)
    {
        var logs =
            await _repository.GetByOrderIdAsync(orderId);

        return logs
            .Select(MapToResponse)
            .ToList();
    }

    private static AuditLogResponseDto MapToResponse(
        AuditLog log)
    {
        return new AuditLogResponseDto
        {
            Id = log.Id,
            OrderId = log.OrderId,
            Action = log.Action,
            Description = log.Description,
            CreatedAt = log.CreatedAt
        };
    }
}