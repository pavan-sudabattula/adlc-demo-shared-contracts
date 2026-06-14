import type { Money } from "./money";

/** Mirrors OrderStatus (C#). */
export enum OrderStatus {
  Pending = "Pending",
  Confirmed = "Confirmed",
  Shipped = "Shipped",
  Delivered = "Delivered",
  Cancelled = "Cancelled",
}

/** A single line on an order. Mirrors OrderLine (C#). */
export interface OrderLine {
  productId: string;
  productName: string;
  quantity: number;
  unitPrice: Money;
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
  total: Money;
  status: OrderStatus;
  createdAt: string; // ISO-8601
}

/** Payload to place a new order. Mirrors CreateOrderRequest (C#). */
export interface CreateOrderRequest {
  customerEmail: string;
  items: { productId: string; quantity: number }[];
}
