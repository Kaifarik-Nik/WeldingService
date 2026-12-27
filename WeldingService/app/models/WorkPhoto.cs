using WeldingService.Models;

public class WorkPhoto
{
    public int Id { get; set; }
    public int PortfolioWorkId { get; set; }
    public PortfolioWork PortfolioWork { get; set; } = null!;
    public required string ImagePath { get; set; }
    public int SortOrder { get; set; }
}