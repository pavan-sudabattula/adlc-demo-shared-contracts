/** A monetary amount in a given ISO-4217 currency. Mirrors Money (C#). */
export interface Money {
  amount: number;
  currency: string;
}

export const formatMoney = (m: Money): string =>
  new Intl.NumberFormat("en-US", { style: "currency", currency: m.currency }).format(m.amount);
