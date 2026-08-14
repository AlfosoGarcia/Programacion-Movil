using PurchaseOrderProcessing.Domain.Entities;
namespace PurchaseOrderProcessing.Application.Interfaces;

public interface IProductRepository
{
    Task<List<Product>> GetAllAsync();

    Task<Product?> GetByIdAsync(int id);

    Task<Product> AddAsync(Product product);

    Task UpdateAsync(Product product);

    Task<bool> ExistsAsync(int id);
}