using System;
using System.Collections.Generic;
using System.Text;

namespace Task16.Threads
{
    public class Statistics
    {
        private readonly object _gate = new object();

        public int Delivered { get; private set; }
        public int Rejected { get; private set; }
        public int SoldPortions { get; private set; }

        public decimal revenue { get; private set; }


        public void AddDelivered(int portions, decimal amount)
        {
            lock (_gate)
            {
                Delivered++;
                SoldPortions += portions;
                revenue += amount;
            }
        }

        public void AddRejected()
        {
            lock (_gate)
            {
                Rejected++;
            }
        }

    }
}

      