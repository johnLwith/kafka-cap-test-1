using DotNetCore.CAP;
using Microsoft.AspNetCore.Mvc;

namespace CapExample;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly ICapPublisher _capPublisher;

    public OrdersController(ICapPublisher capPublisher)
    {
        _capPublisher = capPublisher;
    }

    [HttpPost]
    public async Task<IActionResult> CreateOrder([FromBody] CreateOrderRequest request)
    {
        var orderEvent = new OrderCreatedEvent
        {
            OrderId = new Random().Next(1000, 9999),
            CustomerName = request.CustomerName,
            TotalAmount = request.TotalAmount,
            CreatedAt = DateTime.Now
        };

        await _capPublisher.PublishAsync("order.created", orderEvent);

        return Ok(new { Message = "Order created and event published", OrderId = orderEvent.OrderId });
    }
}

public class CreateOrderRequest
{
    public string CustomerName { get; set; }
    public decimal TotalAmount { get; set; }
}
