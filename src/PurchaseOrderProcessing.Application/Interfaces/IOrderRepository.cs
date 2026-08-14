using PurchaseOrderProcessing.Domain.Entities;
namespace PurchaseOrderProcessing.Application.Interfaces;

public interface IOrderRepository
{
    Task<List<Order>> GetAllAsync();

    Task<Order?> GetByIdAsync(int id);

    Task AddAsync(Order order);
}
