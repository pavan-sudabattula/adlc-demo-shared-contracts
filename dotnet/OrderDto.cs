using System;
using System.Collections.Generic;

namespace ShopFlow.Contracts
{
    public class OrderDto
    {
        public Guid Id { get; private set; }
        public string CustomerEmail { get; private set; }
        public IReadOnlyList<OrderLine> Lines => _lines.AsReadOnly();
        public OrderStatus Status { get; set; }

        private readonly List<OrderLine> _lines;

        public OrderDto(Guid id, string customerEmail, IReadOnlyList<OrderLine> lines)
        {
            Id = id;
            CustomerEmail = customerEmail ?? throw new ArgumentNullException(nameof(customerEmail));
            _lines = new List<OrderLine>(lines ?? throw new ArgumentNullException(nameof(lines)));
            Status = OrderStatus.Pending;  // Default status
        }
    }

    public enum OrderStatus
    {
        Pending,
        Confirmed,
        Shipped,
        Delivered,
        Cancelled
    }
}