using System;
using System.Collections.Generic;
using System.Text;

namespace Task16.Threads
{
    public class Order
    {
        public int Id { get;}
        public string Dish { get; }
        public int Quantity { get; }
        public Decimal Price { get; }
        public bool IsVip { get; }

        public Order(int id, string dish, int quantity, Decimal price, bool isVip)
        {
            Id = id;
            Dish = dish;
            Quantity = quantity;
            Price = price;
            IsVip = isVip;
        }

    }
}
