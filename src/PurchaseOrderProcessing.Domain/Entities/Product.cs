namespace PurchaseOrderProcessing.Domain.Entities;

/// <summary>
/// Representa un producto disponible dentro del inventario.
/// Esta entidad se convierte posteriormente en la tabla Products
/// mediante Entity Framework Core.
/// </summary>
public class Product
{
    // Identificador único del producto.
    public int Id { get; set; }

    // Nombre del producto.
    public string Name { get; set; } = string.Empty;

    // Descripción adicional del producto.
    public string Description { get; set; } = string.Empty;

    // Precio unitario.
    // Se utiliza decimal porque es más adecuado para valores monetarios.
    public decimal Price { get; set; }

    // Cantidad disponible dentro del inventario.
    public int Stock { get; set; }

    // Permite desactivar un producto sin eliminarlo físicamente.
    public bool IsActive { get; set; } = true;

    // Fecha de creación del producto.
    // UTC evita problemas relacionados con diferentes zonas horarias.
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Relación uno-a-muchos:
    // un producto puede aparecer en muchos detalles de órdenes.
    public ICollection<OrderDetail> OrderDetails { get; set; }
        = new List<OrderDetail>();
}