using PurchaseOrderProcessing.Domain.Enums;

namespace PurchaseOrderProcessing.Domain.Entities;

/// <summary>
/// Representa una orden de compra realizada dentro del sistema.
/// Una orden puede contener múltiples productos mediante OrderDetail.
/// </summary>
public class Order
{
    // Identificador único de la orden.
    public int Id { get; set; }

    // Fecha en la que se creó la orden.
    public DateTime Date { get; set; } = DateTime.UtcNow;

    // Total monetario calculado de la orden.
    public decimal Total { get; set; }

    // Estado actual de la orden.
    // Las órdenes comienzan como Pending.
    public OrderStatus Status { get; set; } = OrderStatus.Pending;

    // Relación uno-a-muchos con los detalles de la orden.
    public ICollection<OrderDetail> Details { get; set; }
        = new List<OrderDetail>();

    // Registros de auditoría asociados con la orden.
    public ICollection<AuditLog> AuditLogs { get; set; }
        = new List<AuditLog>();
}