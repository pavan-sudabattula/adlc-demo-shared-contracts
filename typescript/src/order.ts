/**
 * Mirrors OrderStatus (C#). The .NET JSON layer serializes the enum as its
 * underlying integer, so these values must match the C# ordinals.
 */
export enum OrderStatus {
  Pending = 0,
  Confirmed = 1,
  Shipped = 2,
  Delivered = 3,
  Cancelled = 4,
}

/** A single line on an order. Mirrors OrderLine (C#). */
export interface OrderLine {
  productId: string;
  name: string;
  price: number;
  quantity: number;
}

/**
 * An order as exchanged across the platform. Mirrors OrderDto (C#).
 *
 * NOTE: central cross-repo contract — adding a field here is the canonical
 * change that ripples through orders-service, api-gateway and web-frontend.
 */
export interface Order {
  id: string;
  customerEmail: string;
  lines: OrderLine[];
  status: OrderStatus;
}

/** Payload to place a new order. Mirrors CreateOrderRequest (C#). */
export interface CreateOrderRequest {
  customerEmail: string;
  items: { productId: string; quantity: number }[];
}
