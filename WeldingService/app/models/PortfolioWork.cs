namespace WeldingService.Models;

public class PortfolioWork
{
    public int Id { get; set; }
    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;
    public required string Title { get; set; }
    public string? Description { get; set; }
    public ICollection<WorkPhoto> Photos { get; } = new List<WorkPhoto>();
}