namespace WeldingService.Models;

public class Category
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public ICollection<PortfolioWork> Works { get; } = new List<PortfolioWork>();
}