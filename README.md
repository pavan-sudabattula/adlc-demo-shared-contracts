# shared-contracts

The **single source of truth** for every data shape that crosses a service
boundary in the ShopFlow platform. This is the hub of the dependency graph:
every other repo references it.

## Contents

| Project | Consumed by | Purpose |
|---------|-------------|---------|
| `dotnet/ShopFlow.Contracts.csproj` | catalog-service, orders-service, api-gateway | C# DTOs, enums, `ApiRoutes` constants. Published as the `ShopFlow.Contracts` NuGet package. |
| `typescript/@shopflow/contracts` | web-frontend | TypeScript mirror of the same types + gateway routes. |

## The contracts

- `Money` — amount + ISO-4217 currency
- `ProductDto` / `Product` — owned by catalog-service
- `OrderDto` / `Order`, `OrderLine`, `OrderStatus` — owned by orders-service
- `CreateOrderRequest` — frontend → gateway → orders-service
- `ApiRoutes` — canonical route templates

## Why this repo matters for the demo

`OrderDto` (C#) and `Order` (TS) are deliberately the **central contract**.
Adding a field to them is the canonical change that forces coordinated edits
across `orders-service`, `api-gateway` and `web-frontend` — but **not**
`catalog-service`. The knowledge graph makes that blast radius explicit.

> ⚠️ The C# and TypeScript definitions must stay in lockstep. If you change
> one, change the other.
