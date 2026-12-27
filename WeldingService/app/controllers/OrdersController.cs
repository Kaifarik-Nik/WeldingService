using Microsoft.AspNetCore.Mvc;
using WeldingService.Schemas;
using WeldingService.Services;

namespace WeldingService.Controllers;

[ApiController]
[Route("api/orders")]
public class OrdersController(IOrderService service) : ControllerBase
{
    [HttpGet]
    public List<OrderResponse> List() =>
        service.List().Select(OrderResponse.From).ToList();

    [HttpGet("queue")]
    public List<OrderResponse> Queue() =>
        service.Queue().Select(OrderResponse.From).ToList();

    [HttpGet("{id:int}")]
    public OrderResponse Get(int id) =>
        OrderResponse.From(service.Get(id));

    [HttpPost]
    public ActionResult<OrderResponse> Create(OrderWrite input)
    {
        var order = service.Create(input);
        return CreatedAtAction(nameof(Get), new { id = order.Id }, OrderResponse.From(order));
    }

    [HttpPut("{id:int}")]
    public OrderResponse Replace(int id, OrderWrite input) =>
        OrderResponse.From(service.Update(id, input));

    [HttpPatch("{id:int}")]
    public OrderResponse Patch(int id, StatusPatch input) =>
        OrderResponse.From(service.ChangeStatus(id, input.Status!.Value));

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        service.Delete(id);
        return NoContent();
    }
}