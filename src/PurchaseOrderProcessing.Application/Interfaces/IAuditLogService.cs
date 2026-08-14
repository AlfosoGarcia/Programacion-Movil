using PurchaseOrderProcessing.Application.DTOs.Audit;
namespace PurchaseOrderProcessing.Application.Interfaces;

public interface IAuditLogService
{
    Task<List<AuditLogResponseDto>> GetAllAsync();

    Task<List<AuditLogResponseDto>> GetByOrderIdAsync(
        int orderId);
}