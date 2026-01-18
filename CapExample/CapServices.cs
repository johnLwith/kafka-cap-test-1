using DotNetCore.CAP;

namespace CapExample;

public class EmailService : ICapSubscribe
{
    [CapSubscribe("order.created")] //, Group = "email-service")]
    public void HandleOrderCreated(OrderCreatedEvent orderEvent)
    {
        Console.WriteLine($"[EmailService] Order {orderEvent.OrderId} created for {orderEvent.CustomerName}");
        Console.WriteLine($"[EmailService] Sending confirmation email for ${orderEvent.TotalAmount}");
    }
}

public class InventoryService : ICapSubscribe
{
    [CapSubscribe("order.created")] //, Group = "inventory-service")]
    public void UpdateInventory(OrderCreatedEvent orderEvent)
    {
        Console.WriteLine($"[InventoryService] Updating inventory for order {orderEvent.OrderId}");
    }
}
