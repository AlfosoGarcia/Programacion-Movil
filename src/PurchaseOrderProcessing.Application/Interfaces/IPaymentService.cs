using PurchaseOrderProcessing.Application.DTOs.Payments;
namespace PurchaseOrderProcessing.Application.Interfaces;

public interface IPaymentService
{
    Task<PaymentResponseDto> ConfirmPaymentAsync(
        int orderId,
        ConfirmPaymentDto dto);
}