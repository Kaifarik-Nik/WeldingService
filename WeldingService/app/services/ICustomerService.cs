using WeldingService.Models;
using WeldingService.Schemas;

namespace WeldingService.Services;

public interface ICustomerService
{
    Customer CreateCustomer(CustomerCreate input);
}