namespace PurchaseOrderProcessing.Domain.Enums;

/// <summary>
/// Define los únicos estados válidos para una orden.
/// Usar un enum evita manejar estados mediante strings arbitrarios.
/// </summary>
public enum OrderStatus
{
    Pending = 1,
    Paid = 2,
    Cancelled = 3
}