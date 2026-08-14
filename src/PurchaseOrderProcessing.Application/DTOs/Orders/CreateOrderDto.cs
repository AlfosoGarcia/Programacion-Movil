using System.ComponentModel.DataAnnotations;
namespace PurchaseOrderProcessing.Application.DTOs.Orders;

public class CreateOrderDto
{
    [Required]
    [MinLength(1)]
    public List<CreateOrderDetailDto> Details { get; set; } = new();
}

public class CreateOrderDetailDto
{
    [Range(1, int.MaxValue)]
    public int ProductId { get; set; }

    [Range(1, int.MaxValue)]
    public int Quantity { get; set; }
}