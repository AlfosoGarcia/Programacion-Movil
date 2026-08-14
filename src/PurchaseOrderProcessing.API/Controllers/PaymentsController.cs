using Microsoft.AspNetCore.Mvc;
using PurchaseOrderProcessing.Application.DTOs.Payments;
using PurchaseOrderProcessing.Application.Interfaces;

namespace PurchaseOrderProcessing.API.Controllers;

[ApiController]
[Route("api/orders")]
public class PaymentsController : ControllerBase
{
    private readonly IPaymentService _paymentService;

    public PaymentsController(
        IPaymentService paymentService)
    {
        _paymentService = paymentService;
    }

    [HttpPost("{orderId:int}/confirm-payment")]
    public async Task<ActionResult<PaymentResponseDto>>
        ConfirmPayment(
            int orderId,
            ConfirmPaymentDto dto)
    {
        try
        {
            var result =
                await _paymentService.ConfirmPaymentAsync(
                    orderId,
                    dto);

            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new
            {
                message = ex.Message
            });
        }
    }
}