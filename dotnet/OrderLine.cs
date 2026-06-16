using System;

namespace ShopFlow.Contracts
{
    public class OrderLine
    {
        public Guid ProductId { get; private set; }
        public string Name { get; private set; }
        public decimal Price { get; private set; }
        public int Quantity { get; private set; }

        public OrderLine(Guid productId, string name, decimal price, int quantity)
        {
            ProductId = productId;
            Name = name ?? throw new ArgumentNullException(nameof(name));
            Price = price < 0 ? throw new ArgumentOutOfRangeException(nameof(price)) : price;
            Quantity = quantity > 0 ? quantity : throw new ArgumentOutOfRangeException(nameof(quantity));
        }
    }
}