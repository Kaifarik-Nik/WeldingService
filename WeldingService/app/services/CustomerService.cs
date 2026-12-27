using WeldingService.Data;
using WeldingService.Models;
using WeldingService.Repositories;
using WeldingService.Schemas;

namespace WeldingService.Services;

public class CustomerService(
    ICustomerRepository customers,
    IUnitOfWork unitOfWork) : ICustomerService
{
    public Customer CreateCustomer(CustomerCreate input)
    {
        if (new[] { input.Phone, input.Email, input.VkProfile }.All(string.IsNullOrWhiteSpace))
            throw new BusinessRuleException("Укажите телефон, email или профиль ВКонтакте.");
        var customer = input.ToEntity();
        customers.Add(customer);
        unitOfWork.SaveChanges();
        return customer;
    }
}

public sealed class BusinessRuleException(string message) : Exception(message);