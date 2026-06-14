namespace ShopFlow.Contracts;

/// <summary>
/// Payload web-frontend posts (via api-gateway) to orders-service to place
/// a new order.
/// </summary>
public record CreateOrderRequest
{
    public string CustomerEmail { get; init; } = string.Empty;
    public IReadOnlyList<OrderItemRequest> Items { get; init; } = Array.Empty<OrderItemRequest>();
}

public record OrderItemRequest
{
    public Guid ProductId { get; init; }
    public int Quantity { get; init; }
}
