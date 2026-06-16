using System;

namespace ShopFlow.Contracts
{
    public class Money
    {
        public decimal Amount { get; }

        public Money(decimal amount)
        {
            Amount = amount;
        }
    }
}