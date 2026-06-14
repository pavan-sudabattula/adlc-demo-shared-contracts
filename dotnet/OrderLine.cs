namespace ShopFlow.Contracts;

/// <summary>
/// A single line on an order: a product, a quantity and the price captured
/// at the time the order was placed.
/// </summary>
public record OrderLine
{
    public Guid ProductId { get; init; }
    public string ProductName { get; init; } = string.Empty;
    public int Quantity { get; init; }
    public Money UnitPrice { get; init; } = Money.Zero();

    public Money LineTotal => UnitPrice.Multiply(Quantity);
}
