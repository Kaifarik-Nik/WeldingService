using Microsoft.AspNetCore.Mvc;
using WeldingService.Schemas;
using WeldingService.Services;

namespace WeldingService.Controllers;

[ApiController]
[Route("api/customers")]
public class CustomersController(ICustomerService service) : ControllerBase
{
    [HttpPost]
    public ActionResult<CustomerResponse> Create(CustomerCreate input)
    {
        var customer = service.CreateCustomer(input);
        return StatusCode(201, CustomerResponse.From(customer));
    }
}