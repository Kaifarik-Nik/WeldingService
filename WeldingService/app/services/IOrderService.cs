using WeldingService.Models;
using WeldingService.Schemas;

namespace WeldingService.Services;

public interface IOrderService
{
    List<Order> List();
    List<Order> Queue();
    Order Get(int id);
    Order Create(OrderWrite input);
    Order Update(int id, OrderWrite input);
    Order ChangeStatus(int id, OrderStatus status);
    void Delete(int id);
}