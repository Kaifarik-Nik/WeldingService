
using Microsoft.EntityFrameworkCore;
using WeldingService.Data;
using WeldingService.Models;
using WeldingService.Repositories;
using Xunit;

namespace WeldingService.Tests;

public class RepositoryCrudTests
{
    [Fact]
    public void Repositories_ShouldPerformCrudOperations()
    {
        // Получаем отдельную строку подключения для тестов.
        var connectionString =
            Environment.GetEnvironmentVariable("WELDING_TEST_CONNECTION");

        Assert.False(
            string.IsNullOrWhiteSpace(connectionString),
            "Не задана переменная WELDING_TEST_CONNECTION.");

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(connectionString)
            .Options;

        using var db = new AppDbContext(options);

        // Применяем миграции к тестовой базе.
        db.Database.Migrate();

        // Все тестовые изменения будут отменены в конце.
        using var transaction = db.Database.BeginTransaction();

        var customerRepository = new CustomerRepository(db);
        var orderRepository = new OrderRepository(db);

        // 1. CREATE: создаём заказчика.
        var customer = new Customer
        {
            Name = "Тестовый заказчик",
            Phone = "+79990000001"
        };

        customerRepository.Add(customer);
        db.SaveChanges();

        Assert.True(customer.Id > 0);

        // 2. READ: проверяем существование заказчика.
        Assert.True(customerRepository.Exists(customer.Id));
        Assert.False(customerRepository.Exists(-1));

        // 3. CREATE: создаём заказ.
        var order = new Order
        {
            CustomerId = customer.Id,
            Description = "Тестовое изготовление ворот",
            SiteAddress = "Тестовый адрес",
            AgreedPrice = 25000m,
            Status = OrderStatus.New
        };

        orderRepository.Add(order);
        db.SaveChanges();

        Assert.True(order.Id > 0);

        // 4. READ: получаем заказ вместе с заказчиком.
        var loadedOrder =
            orderRepository.GetByIdWithDetails(order.Id);

        Assert.NotNull(loadedOrder);
        Assert.Equal(customer.Name, loadedOrder.Customer.Name);

        // 5. UPDATE: изменяем заказ.
        var updatedOrder = new Order
        {
            Id = order.Id,
            CustomerId = customer.Id,
            Description = "Изготовление металлических ворот",
            SiteAddress = "Новый адрес",
            AgreedPrice = 30000m,
            Status = OrderStatus.Manufacturing
        };

        Assert.True(orderRepository.Update(updatedOrder));
        db.SaveChanges();

        var result = orderRepository.GetByIdWithDetails(order.Id);

        Assert.NotNull(result);
        Assert.Equal(
            "Изготовление металлических ворот",
            result.Description);
        Assert.Equal(30000m, result.AgreedPrice);
        Assert.Equal(OrderStatus.Manufacturing, result.Status);

        // 6. DELETE: удаляем заказ.
        Assert.True(orderRepository.Delete(order.Id));
        db.SaveChanges();

        Assert.Null(orderRepository.GetByIdWithDetails(order.Id));

        // Проверяем обработку отсутствующей записи.
        Assert.False(orderRepository.Delete(-1));

        transaction.Rollback();
    }
}
