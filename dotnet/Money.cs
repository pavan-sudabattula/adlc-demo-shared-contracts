namespace ShopFlow.Contracts;

/// <summary>
/// A monetary amount in a given ISO-4217 currency. Used by both product
/// pricing (catalog-service) and order totals (orders-service).
/// </summary>
public record Money(decimal Amount, string Currency = "USD")
{
    public static Money Zero(string currency = "USD") => new(0m, currency);

    public Money Add(Money other)
    {
        if (other.Currency != Currency)
            throw new InvalidOperationException($"Cannot add {other.Currency} to {Currency}.");
        return this with { Amount = Amount + other.Amount };
    }

    public Money Multiply(int quantity) => this with { Amount = Amount * quantity };
}
