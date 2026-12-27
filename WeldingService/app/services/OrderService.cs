using WeldingService.Data;
using WeldingService.Models;
using WeldingService.Repositories;
using WeldingService.Schemas;

namespace WeldingService.Services;

public class OrderService(
    IOrderRepository orders,
    ICustomerRepository customers,
    IPortfolioLookup portfolio,
    IUnitOfWork unitOfWork) : IOrderService
{
    public List<Order> List() => orders.GetAllWithDetails();
    public List<Order> Queue() => orders.GetQueue();

    public Order Get(int id) => orders.GetByIdWithDetails(id)
        ?? throw new OrderNotFoundException("Заказ не найден.");

    public Order Create(OrderWrite input)
    {
        if (input.Status != OrderStatus.New)
            throw new BusinessRuleException("Начальный статус заказа — New.");

        Validate(input, OrderStatus.New);
        var order = input.ToEntity();
        orders.Add(order);
        unitOfWork.SaveChanges();
        return Get(order.Id);
    }

    public Order Update(int id, OrderWrite input)
    {
        var current = Get(id);
        Validate(input, current.Status);
        Persist(input.ToEntity(id));
        return Get(id);
    }

    public Order ChangeStatus(int id, OrderStatus status)
    {
        var order = Get(id);
        OrderStatusRules.Check(order.Status, status, order.PlannedStart);
        order.Status = status;
        Persist(order);
        return order;
    }

    private void Persist(Order order)
    {
        if (!orders.Update(order))
            throw new OrderNotFoundException("Заказ не найден.");
        unitOfWork.SaveChanges();
    }

    public void Delete(int id)
    {
        if (!orders.Delete(id))
            throw new OrderNotFoundException("Заказ не найден.");
        unitOfWork.SaveChanges();
    }

    private void Validate(OrderWrite input, OrderStatus current)
    {
        if (input.DueDate < input.PlannedStart)
            throw new BusinessRuleException("Срок выполнения раньше даты начала.");
        if (input.AgreedPrice is decimal price &&
            (price < 0 || price >= 1_000_000_000_000m || decimal.Round(price, 2) != price))
            throw new BusinessRuleException(
                "Цена должна быть от 0 до 999999999999,99 с точностью до копеек.");
        OrderStatusRules.Check(current, input.Status, input.PlannedStart);
        if (!customers.Exists(input.CustomerId))
            throw new BusinessRuleException("Заказчик с таким номером не существует.");
        if (input.PortfolioWorkId is int work && !portfolio.Exists(work))
            throw new BusinessRuleException("Образец не найден в портфолио.");
    }
}

public sealed class OrderNotFoundException(string message) : Exception(message);