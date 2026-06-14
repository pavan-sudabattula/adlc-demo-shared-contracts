namespace ShopFlow.Contracts;

/// <summary>
/// An order as exchanged across the platform. Created and mutated by
/// orders-service, forwarded by api-gateway, displayed by web-frontend.
///
/// NOTE: This is the central cross-repo contract. Adding a field here is
/// the canonical "ripples through multiple repos" change for the demo.
/// </summary>
public record OrderDto
{
    public Guid Id { get; init; }
    public string CustomerEmail { get; init; } = string.Empty;
    public IReadOnlyList<OrderLine> Lines { get; init; } = Array.Empty<OrderLine>();
    public Money Total { get; init; } = Money.Zero();
    public OrderStatus Status { get; init; } = OrderStatus.Pending;
    public DateTime CreatedAt { get; init; }
}
