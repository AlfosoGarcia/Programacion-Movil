namespace PurchaseOrderProcessing.Domain.Entities;

/// <summary>
/// Representa una línea o detalle dentro de una orden.
/// Permite relacionar una orden con los productos comprados.
/// </summary>
public class OrderDetail
{
    public int Id { get; set; }

    // Clave foránea hacia Order.
    public int OrderId { get; set; }

    // Clave foránea hacia Product.
    public int ProductId { get; set; }

    // Cantidad del producto solicitada.
    public int Quantity { get; set; }

    // Precio del producto en el momento de realizar la compra.
    // Se guarda para conservar el precio histórico aunque
    // posteriormente cambie el precio del producto.
    public decimal UnitPrice { get; set; }

    // Resultado de Quantity * UnitPrice.
    public decimal Subtotal { get; set; }

    // Propiedades de navegación utilizadas por Entity Framework.
    public Order Order { get; set; } = null!;
    public Product Product { get; set; } = null!;
}