using System.ComponentModel.DataAnnotations;
using WeldingService.Models;

namespace WeldingService.Schemas;

public record OrderWrite(
    [Range(1, int.MaxValue)] int CustomerId,
    [Required, MaxLength(4000)] string Description,
    int? PortfolioWorkId = null,
    string? SiteAddress = null,
    decimal? AgreedPrice = null,
    DateOnly? PlannedStart = null,
    DateOnly? DueDate = null,
    OrderStatus Status = OrderStatus.New)
{
    public Order ToEntity(int id = 0) => new()
    {
        Id = id,
        CustomerId = CustomerId,
        Description = Description.Trim(),
        PortfolioWorkId = PortfolioWorkId,
        SiteAddress = SiteAddress?.Trim(),
        PlannedStart = PlannedStart,
        DueDate = DueDate,
        AgreedPrice = AgreedPrice,
        Status = Status
    };
}

public record OrderResponse(
    int Id, int CustomerId, string CustomerName, string Description,
    int? PortfolioWorkId, string? WorkTitle, string? SiteAddress,
    decimal? AgreedPrice, DateOnly? PlannedStart, DateOnly? DueDate,
    OrderStatus Status, DateTime CreatedAtUtc)
{
    public static OrderResponse From(Order o) => new(
        o.Id, o.CustomerId, o.Customer.Name, o.Description,
        o.PortfolioWorkId, o.PortfolioWork?.Title, o.SiteAddress,
        o.AgreedPrice, o.PlannedStart, o.DueDate, o.Status, o.CreatedAtUtc);
}

public record StatusPatch([Required] OrderStatus? Status);