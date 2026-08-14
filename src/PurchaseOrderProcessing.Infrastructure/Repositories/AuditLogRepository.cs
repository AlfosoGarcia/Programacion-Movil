using Microsoft.EntityFrameworkCore;
using PurchaseOrderProcessing.Application.Interfaces;
using PurchaseOrderProcessing.Domain.Entities;
using PurchaseOrderProcessing.Infrastructure.Data;

namespace PurchaseOrderProcessing.Infrastructure.Repositories;

public class AuditLogRepository : IAuditLogRepository
{
    private readonly ApplicationDbContext _context;

    public AuditLogRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(AuditLog auditLog)
    {
        await _context.AuditLogs.AddAsync(auditLog);
    }

    public async Task<List<AuditLog>> GetAllAsync()
    {
        return await _context.AuditLogs
            .AsNoTracking()
            .Include(a => a.Order)
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync();
    }

    public async Task<List<AuditLog>> GetByOrderIdAsync(
        int orderId)
    {
        return await _context.AuditLogs
            .AsNoTracking()
            .Where(a => a.OrderId == orderId)
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync();
    }
}