using PurchaseOrderProcessing.Domain.Entities;
namespace PurchaseOrderProcessing.Application.Interfaces;

public interface IAuditLogRepository
{
    Task AddAsync(AuditLog auditLog);

    Task<List<AuditLog>> GetAllAsync();

    Task<List<AuditLog>> GetByOrderIdAsync(int orderId);
}