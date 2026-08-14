using PurchaseOrderProcessing.Application.DTOs.Orders;
namespace PurchaseOrderProcessing.Application.Interfaces;

public interface IOrderService
{
    Task<List<OrderResponseDto>> GetAllAsync();

    Task<OrderResponseDto?> GetByIdAsync(int id);

    Task<OrderResponseDto> CreateAsync(CreateOrderDto dto);
}