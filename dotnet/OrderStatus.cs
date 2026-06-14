namespace ShopFlow.Contracts;

/// <summary>
/// Lifecycle of an order. Set by orders-service, surfaced through
/// api-gateway and rendered by web-frontend.
/// </summary>
public enum OrderStatus
{
    Pending = 0,
    Confirmed = 1,
    Shipped = 2,
    Delivered = 3,
    Cancelled = 4
}
