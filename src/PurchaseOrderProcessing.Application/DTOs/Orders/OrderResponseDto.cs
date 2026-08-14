namespace PurchaseOrderProcessing.Application.DTOs.Orders;

public class OrderResponseDto
{
    public int Id { get; set; }

    public DateTime Date { get; set; }

    public decimal Total { get; set; }

    public string Status { get; set; } = string.Empty;

    public List<OrderDetailResponseDto> Details { get; set; } = new();
}

public class OrderDetailResponseDto
{
    public int ProductId { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public decimal Subtotal { get; set; }
}