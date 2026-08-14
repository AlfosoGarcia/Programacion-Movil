using PurchaseOrderProcessing.Application.DTOs.Orders;
using PurchaseOrderProcessing.Application.Interfaces;
using PurchaseOrderProcessing.Domain.Entities;
using PurchaseOrderProcessing.Domain.Enums;

namespace PurchaseOrderProcessing.Application.Services;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepository;
    private readonly IProductRepository _productRepository;
    private readonly IUnitOfWork _unitOfWork;

    public OrderService(
        IOrderRepository orderRepository,
        IProductRepository productRepository,
        IUnitOfWork unitOfWork)
    {
        _orderRepository = orderRepository;
        _productRepository = productRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<List<OrderResponseDto>> GetAllAsync()
    {
        var orders = await _orderRepository.GetAllAsync();

        return orders
            .Select(MapToResponse)
            .ToList();
    }

    public async Task<OrderResponseDto?> GetByIdAsync(int id)
    {
        var order = await _orderRepository.GetByIdAsync(id);

        if (order is null)
            return null;

        return MapToResponse(order);
    }

    public async Task<OrderResponseDto> CreateAsync(
        CreateOrderDto dto)
    {
        ValidateDetails(dto);

        await using var transaction =
            await _unitOfWork.BeginTransactionAsync();

        try
        {
            var order = new Order
            {
                Date = DateTime.UtcNow,
                Status = OrderStatus.Pending,
                Total = 0
            };

            foreach (var detailDto in dto.Details)
            {
                var product =
                    await _productRepository.GetByIdAsync(
                        detailDto.ProductId);

                if (product is null)
                {
                    throw new InvalidOperationException(
                        $"El producto con ID {detailDto.ProductId} no existe.");
                }

                if (!product.IsActive)
                {
                    throw new InvalidOperationException(
                        $"El producto '{product.Name}' no está activo.");
                }

                if (product.Stock < detailDto.Quantity)
                {
                    throw new InvalidOperationException(
                        $"Stock insuficiente para el producto '{product.Name}'. " +
                        $"Stock disponible: {product.Stock}. " +
                        $"Cantidad solicitada: {detailDto.Quantity}.");
                }

                var subtotal =
                    product.Price * detailDto.Quantity;

                var detail = new OrderDetail
                {
                    ProductId = product.Id,
                    Quantity = detailDto.Quantity,
                    UnitPrice = product.Price,
                    Subtotal = subtotal
                };

                order.Details.Add(detail);

                product.Stock -= detailDto.Quantity;

                order.Total += subtotal;
            }

            await _orderRepository.AddAsync(order);

            await _unitOfWork.SaveChangesAsync();

            await transaction.CommitAsync();

            return MapToResponse(order);
        }
        catch
        {
            await transaction.RollbackAsync();

            throw;
        }
    }

    private static void ValidateDetails(CreateOrderDto dto)
    {
        if (dto.Details is null || dto.Details.Count == 0)
        {
            throw new InvalidOperationException(
                "La orden debe contener al menos un producto.");
        }

        var duplicatedProducts = dto.Details
            .GroupBy(d => d.ProductId)
            .Where(g => g.Count() > 1)
            .Select(g => g.Key)
            .ToList();

        if (duplicatedProducts.Count > 0)
        {
            throw new InvalidOperationException(
                "No se puede repetir el mismo producto dentro de una orden.");
        }
    }

    private static OrderResponseDto MapToResponse(
        Order order)
    {
        return new OrderResponseDto
        {
            Id = order.Id,
            Date = order.Date,
            Total = order.Total,
            Status = order.Status.ToString(),

            Details = order.Details
                .Select(detail => new OrderDetailResponseDto
                {
                    ProductId = detail.ProductId,
                    ProductName = detail.Product.Name,
                    Quantity = detail.Quantity,
                    UnitPrice = detail.UnitPrice,
                    Subtotal = detail.Subtotal
                })
                .ToList()
        };
    }
}