using PurchaseOrderProcessing.Domain.Enums;

namespace PurchaseOrderProcessing.Domain.Entities;

public class Order
{
    public int Id { get; set; }

    public DateTime Date { get; set; } = DateTime.UtcNow;

    public decimal Total { get; set; }

    public OrderStatus Status { get; set; } = OrderStatus.Pending;

    public ICollection<OrderDetail> Details { get; set; }
        = new List<OrderDetail>();

    public ICollection<AuditLog> AuditLogs { get; set; }
        = new List<AuditLog>();
}