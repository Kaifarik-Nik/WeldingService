using Microsoft.EntityFrameworkCore;
using WeldingService.Data;
using WeldingService.Models;

namespace WeldingService.Repositories;

public class OrderRepository(AppDbContext db) : IOrderRepository
{
    private IQueryable<Order> Details() => db.Orders
        .Include(o => o.Customer)
        .Include(o => o.PortfolioWork).ThenInclude(w => w!.Category);

    private Order? GetById(int id) => db.Orders.Find(id);
    public Order? GetByIdWithDetails(int id) => Details().FirstOrDefault(o => o.Id == id);
    public List<Order> GetAllWithDetails() => Details().AsNoTracking().OrderBy(o => o.Id).ToList();

    // Сначала запланированные работы, затем обращения без даты.
    public List<Order> GetQueue() => Details().AsNoTracking()
        .Where(o => o.Status != OrderStatus.Completed && o.Status != OrderStatus.Cancelled)
        .OrderBy(o => o.PlannedStart == null)
        .ThenBy(o => o.PlannedStart).ThenBy(o => o.CreatedAtUtc).ThenBy(o => o.Id)
        .ToList();


    public void Add(Order order) => db.Orders.Add(order);

    // Обновляем поля заказа, не перезаписывая данные клиента и портфолио.
    public bool Update(Order order)
    {
        var current = GetById(order.Id);
        if (current is null) return false;
        current.CustomerId = order.CustomerId;
        current.PortfolioWorkId = order.PortfolioWorkId;
        current.Description = order.Description;
        current.SiteAddress = order.SiteAddress;
        current.AgreedPrice = order.AgreedPrice;
        current.PlannedStart = order.PlannedStart;
        current.DueDate = order.DueDate;
        current.Status = order.Status;
        return true;
    }

    public bool Delete(int id)
    {
        var order = GetById(id);
        if (order is null) return false;
        db.Orders.Remove(order);
        return true;
    }
}