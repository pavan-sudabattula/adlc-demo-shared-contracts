import type { Money } from "./money";

/** A purchasable product. Mirrors ProductDto (C#). Owned by catalog-service. */
export interface Product {
  id: string;
  sku: string;
  name: string;
  description: string;
  price: Money;
  stockQuantity: number;
}
