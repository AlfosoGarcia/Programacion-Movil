using Microsoft.Extensions.Logging;
using PurchaseOrderProcessing.Application.DTOs.Payments;
using PurchaseOrderProcessing.Application.Interfaces;
using PurchaseOrderProcessing.Domain.Entities;
using PurchaseOrderProcessing.Domain.Enums;

namespace PurchaseOrderProcessing.Application.Services;

public class PaymentService : IPaymentService
{
    private readonly IOrderRepository _orderRepository;
    private readonly IAuditLogRepository _auditLogRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<PaymentService> _logger;

    public PaymentService(
        IOrderRepository orderRepository,
        IAuditLogRepository auditLogRepository,
        IUnitOfWork unitOfWork,
        ILogger<PaymentService> logger)
    {
        _orderRepository = orderRepository;
        _auditLogRepository = auditLogRepository;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<PaymentResponseDto>
        ConfirmPaymentAsync(
            int orderId,
            ConfirmPaymentDto dto)
    {
        _logger.LogInformation(
            "Iniciando confirmación de pago para la orden {OrderId}",
            orderId);

        var order =
            await _orderRepository.GetByIdAsync(orderId);

        if (order is null)
        {
            _logger.LogWarning(
                "No se encontró la orden {OrderId}",
                orderId);

            throw new InvalidOperationException(
                $"No se encontró la orden con ID {orderId}.");
        }

        if (order.Status == OrderStatus.Paid)
        {
            _logger.LogWarning(
                "La orden {OrderId} ya está pagada",
                orderId);

            throw new InvalidOperationException(
                $"La orden {orderId} ya fue pagada.");
        }

        if (order.Status != OrderStatus.Pending)
        {
            _logger.LogWarning(
                "La orden {OrderId} tiene un estado inválido para pago: {Status}",
                orderId,
                order.Status);

            throw new InvalidOperationException(
                $"La orden {orderId} no se encuentra en estado Pending.");
        }

        await using var transaction =
            await _unitOfWork.BeginTransactionAsync();

        try
        {
            var confirmedAt = DateTime.UtcNow;

            order.Status = OrderStatus.Paid;

            var auditLog = new AuditLog
            {
                OrderId = order.Id,
                Action = "PAYMENT_CONFIRMED",
                Description =
                    $"Pago confirmado. " +
                    $"Referencia: {dto.PaymentReference}. " +
                    $"Total: {order.Total:F2}.",
                CreatedAt = confirmedAt
            };

            await _auditLogRepository.AddAsync(auditLog);

            await _unitOfWork.SaveChangesAsync();

            await transaction.CommitAsync();

            _logger.LogInformation(
                "Pago confirmado correctamente para la orden {OrderId}. Referencia {PaymentReference}",
                orderId,
                dto.PaymentReference);

            return new PaymentResponseDto
            {
                OrderId = order.Id,
                Status = order.Status.ToString(),
                PaymentReference = dto.PaymentReference,
                ConfirmedAt = confirmedAt
            };
        }
        catch
        {
            await transaction.RollbackAsync();

            _logger.LogError(
                "Error al confirmar el pago de la orden {OrderId}. Se realizó rollback.",
                orderId);

            throw;
        }
    }
}