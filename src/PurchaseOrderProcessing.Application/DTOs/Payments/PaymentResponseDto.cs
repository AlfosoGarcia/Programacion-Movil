namespace PurchaseOrderProcessing.Application.DTOs.Payments;

public class PaymentResponseDto
{
    public int OrderId { get; set; }

    public string Status { get; set; } = string.Empty;

    public string PaymentReference { get; set; }
        = string.Empty;

    public DateTime ConfirmedAt { get; set; }
}