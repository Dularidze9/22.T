using System;
using System.Collections.Generic;
using System.Text;

namespace Task16.Threads
{
    public class Warehouse
    {
        private readonly Dictionary<string, int> _stock;
        private readonly object _gate = new object();

        public Warehouse(Dictionary<string, int> stock)
        {
            _stock = stock;
        }

        public bool TryReserve(string dish, int quantity)
        {
            lock (_gate)
            {
                if (_stock.ContainsKey(dish) && _stock[dish] >= quantity)
                {
                    _stock[dish] -= quantity;
                    return true;
                }
                return false;
            }
        }

        public int totalLeft()
        {
            lock (_gate) return _stock.Values.Sum();
            
        }
    }
}


