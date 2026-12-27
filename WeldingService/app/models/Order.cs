namespace WeldingService.Models;

// Одна заявка проходит путь от первого обращения до выдачи изделия.
public class Order
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;
    public int? PortfolioWorkId { get; set; }
    public PortfolioWork? PortfolioWork { get; set; }
    public required string Description { get; set; }
    public string? SiteAddress { get; set; }
    public decimal? AgreedPrice { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateOnly? PlannedStart { get; set; }
    public DateOnly? DueDate { get; set; }
    public OrderStatus Status { get; set; } = OrderStatus.New;
}