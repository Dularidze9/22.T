using Task16.Threads;

class OrderProcessor
{
    private readonly Warehouse _warehouse;
    private readonly CourierService _couriers;
    private readonly Statistics _statistics;
    private readonly Func<Order, decimal> _priceRule;
    private readonly OrderReport _report;

    public event EventHandler<Order>? OrderDelivered;

    public OrderProcessor(Warehouse warehouse, CourierService couriers,
        Statistics statistics, Func<Order, decimal> priceRule, OrderReport report)
    {
        _warehouse = warehouse;
        _couriers = couriers;
        _statistics = statistics;
        _priceRule = priceRule;
        _report = report;
    }

    public void ProcessAll(List<Order> orders)
    {
        using var countdown = new CountdownEvent(orders.Count);

        foreach (var order in orders)
        {
            ThreadPool.QueueUserWorkItem(_ =>
            {
                try { Process(order); }
                finally { countdown.Signal(); }
            });
        }

        countdown.Wait();
    }

    private void Process(Order order)
    {
        if (!_warehouse.TryReserve(order.Dish, order.Quantity))
        {
            _statistics.AddRejected();
            _report(order, "rejected");
            return;
        }

        _couriers.take();
        try
        {
            Thread.Sleep(Random.Shared.Next(100, 301)); // delivery, no lock held
        }
        finally
        {
            _couriers.Return();
        }

        _statistics.AddDelivered(order.Quantity, _priceRule(order));
        _report(order, "delivered");
        OrderDelivered?.Invoke(this, order);
    }
}