namespace ReportingService.Models;


public class ProductChangeLog
{
    public Guid Id { get; set; }
    public Guid MessageId { get; set; }
    public Guid ProductId { get; set; }
    public string EventType { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string Category { get; set; } = string.Empty;
    public DateTime OccurredAt { get; set; }
}
