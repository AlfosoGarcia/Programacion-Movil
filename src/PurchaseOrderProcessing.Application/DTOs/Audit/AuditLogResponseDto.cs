namespace PurchaseOrderProcessing.Application.DTOs.Audit;

public class AuditLogResponseDto
{
    public int Id { get; set; }

    public int? OrderId { get; set; }

    public string Action { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }
}