using System.ComponentModel.DataAnnotations;
namespace PurchaseOrderProcessing.Application.DTOs.Payments;

public class ConfirmPaymentDto
{
    [Required]
    [StringLength(100, MinimumLength = 3)]
    public string PaymentReference { get; set; }
        = string.Empty;
}