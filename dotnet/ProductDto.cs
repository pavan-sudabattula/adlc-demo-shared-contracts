namespace ShopFlow.Contracts;

/// <summary>
/// A purchasable product. Owned by catalog-service; referenced by
/// orders-service when building order lines.
/// </summary>
public record ProductDto
{
    public Guid Id { get; init; }
    public string Sku { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public Money Price { get; init; } = Money.Zero();
    public int StockQuantity { get; init; }
}
