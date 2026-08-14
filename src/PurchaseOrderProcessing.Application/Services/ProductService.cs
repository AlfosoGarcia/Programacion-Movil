using PurchaseOrderProcessing.Application.DTOs.Products;
using PurchaseOrderProcessing.Application.Interfaces;
using PurchaseOrderProcessing.Domain.Entities;

namespace PurchaseOrderProcessing.Application.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _repository;

    public ProductService(IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<ProductResponseDto>> GetAllAsync()
    {
        var products = await _repository.GetAllAsync();

        return products
            .Select(MapToResponse)
            .ToList();
    }

    public async Task<ProductResponseDto?> GetByIdAsync(int id)
    {
        var product = await _repository.GetByIdAsync(id);

        if (product is null)
            return null;

        return MapToResponse(product);
    }

    public async Task<ProductResponseDto> CreateAsync(
        CreateProductDto dto)
    {
        var product = new Product
        {
            Name = dto.Name.Trim(),
            Description = dto.Description.Trim(),
            Price = dto.Price,
            Stock = dto.Stock,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        var createdProduct =
            await _repository.AddAsync(product);

        return MapToResponse(createdProduct);
    }

    public async Task<ProductResponseDto?> UpdateAsync(
        int id,
        UpdateProductDto dto)
    {
        var product = await _repository.GetByIdAsync(id);

        if (product is null)
            return null;

        product.Name = dto.Name.Trim();
        product.Description = dto.Description.Trim();
        product.Price = dto.Price;
        product.Stock = dto.Stock;
        product.IsActive = dto.IsActive;

        await _repository.UpdateAsync(product);

        return MapToResponse(product);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var product = await _repository.GetByIdAsync(id);

        if (product is null)
            return false;

        product.IsActive = false;

        await _repository.UpdateAsync(product);

        return true;
    }

    private static ProductResponseDto MapToResponse(
        Product product)
    {
        return new ProductResponseDto
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            Stock = product.Stock,
            IsActive = product.IsActive,
            CreatedAt = product.CreatedAt
        };
    }
}