namespace PurchaseOrderProcessing.Domain.Entities;

/// <summary>
/// Almacena acciones importantes realizadas sobre una orden.
/// Se utiliza principalmente para mantener trazabilidad y auditoría.
/// </summary>
public class AuditLog
{
    public int Id { get; set; }

    // Es nullable porque el registro puede mantenerse
    // incluso si posteriormente la orden deja de existir.
    public int? OrderId { get; set; }

    // Tipo de acción realizada.
    // Ejemplo: PAYMENT_CONFIRMED.
    public string Action { get; set; } = string.Empty;

    // Información adicional sobre la acción.
    public string Description { get; set; } = string.Empty;

    // Momento en el que se registró la acción.
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Propiedad de navegación hacia la orden.
    public Order? Order { get; set; }
}