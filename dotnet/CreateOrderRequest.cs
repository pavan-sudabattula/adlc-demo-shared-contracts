using System;
using System.Collections.Generic;

namespace ShopFlow.Contracts
{
    public class CreateOrderRequest
    {
        public string CustomerEmail { get; set; }
        public List<OrderItemRequest> Items { get; set; }

        // Other properties, constructors, methods...
    }

    public class OrderItemRequest
    {
        public Guid ProductId { get; set; }
        public int Quantity { get; set; }

        // Other properties, constructors, methods...
    }
}