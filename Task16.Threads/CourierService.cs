using System;
using System.Collections.Generic;
using System.Text;

namespace Task16.Threads
{
    public class CourierService
    {
        private readonly object _gate = new object();
        private readonly int _total;
        private int _free;

        public int peakBusy { get; private set; }

        public CourierService(int total)
        {
            _total = total;
            _free = total;
        }

        public void take()
        {
            lock (_gate)
            {
                while(_free == 0)
                {
                    Monitor.Wait(_gate);
                }

                _free--;

                peakBusy = Math.Max(peakBusy, _total - _free);
            }
        }
        public void Return()
        {
            lock (_gate)
            {
                _free++;
                Monitor.Pulse(_gate);
            }
        }

    }
}
