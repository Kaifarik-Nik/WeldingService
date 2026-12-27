using WeldingService.Models;

namespace WeldingService.Services;

public static class OrderStatusRules
{
    public static void Check(OrderStatus current, OrderStatus next, DateOnly? start)
    {
        if (!Enum.IsDefined(next))
            throw new BusinessRuleException("Неизвестный статус.");

        if (next == OrderStatus.Scheduled && start is null)
            throw new BusinessRuleException("Укажите дату начала работ.");

        if (current == next) return;

        if (current is OrderStatus.Completed or OrderStatus.Cancelled)
            throw new BusinessRuleException("Статус закрытого заказа менять нельзя.");

        // Замер, эскиз, покраска и монтаж нужны только для части заказов.
        bool allowed = next switch
        {
            OrderStatus.Cancelled => true,
            OrderStatus.Consultation => current == OrderStatus.New,
            OrderStatus.Measurement => current is OrderStatus.New
                or OrderStatus.Consultation,
            OrderStatus.Sketch => current is OrderStatus.New
                or OrderStatus.Consultation or OrderStatus.Measurement,
            OrderStatus.Scheduled => current is OrderStatus.New
                or OrderStatus.Consultation or OrderStatus.Measurement
                or OrderStatus.Sketch,
            OrderStatus.Manufacturing => current == OrderStatus.Scheduled,
            OrderStatus.Painting => current == OrderStatus.Manufacturing,
            OrderStatus.Installation => current is OrderStatus.Manufacturing
                or OrderStatus.Painting,
            OrderStatus.Completed => current is OrderStatus.Manufacturing
                or OrderStatus.Painting or OrderStatus.Installation,
            _ => false
        };

        if (!allowed)
            throw new BusinessRuleException($"Переход {current} → {next} запрещён.");
    }
}