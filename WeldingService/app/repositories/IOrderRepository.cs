using WeldingService.Models;

namespace WeldingService.Repositories;

public interface IOrderRepository
{
    Order? GetByIdWithDetails(int id);
    List<Order> GetAllWithDetails();
    List<Order> GetQueue();
    void Add(Order order);
    bool Update(Order order);
    bool Delete(int id);
}