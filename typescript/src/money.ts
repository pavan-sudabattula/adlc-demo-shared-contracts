/** A monetary amount. Mirrors Money (C#). */
export interface Money {
  amount: number;
}

/**
 * Formats a monetary amount for display. Accepts either a {@link Money} object
 * (product prices) or a raw number (order-line prices are plain decimals in the
 * C# contract). The C# Money no longer carries a currency, so amounts are
 * rendered in USD purely for presentation.
 */
export const formatMoney = (value: Money | number): string => {
  const amount = typeof value === "number" ? value : value.amount;
  return new Intl.NumberFormat("en-US", {
    style: "currency",
    currency: "USD",
  }).format(amount);
};
