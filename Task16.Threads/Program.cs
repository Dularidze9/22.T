using Task16.Threads;

var warehouse = new Warehouse(new() { ["Pizza"] = 25, ["Burger"] = 30, ["Sushi"] = 15 });
var couriers = new CourierService(5);
var statistics = new Statistics();

var prices = new Dictionary<string, decimal>
{
    ["Pizza"] = 12m,
    ["Burger"] = 8m,
    ["Sushi"] = 15m
};
string[] dishes = prices.Keys.ToArray();

var orders = Enumerable.Range(1, 40).Select(id =>
{
    string dish = dishes[id % dishes.Length];
    return new Order(id, dish, id % 3 + 1, prices[dish], isVip: id % 5 == 0);
}).ToList();

Func<Order, decimal> priceRule = o => o.Quantity * o.Price * (o.IsVip ? 0.9m : 1m);

var processor = new OrderProcessor(warehouse, couriers, statistics, priceRule,
    (order, result) => Console.WriteLine(
        $"Order {order.Id} ({order.Dish} x{order.Quantity}): {result}"));

processor.OrderDelivered += (sender, order) =>
    Console.WriteLine($"  Delivered to customer {order.Id}");

processor.ProcessAll(orders);

int sold = statistics.SoldPortions;
int left = warehouse.totalLeft();

Console.WriteLine($"\nDelivered: {statistics.Delivered}, rejected: {statistics.Rejected}");
Console.WriteLine($"Revenue: {statistics.revenue:F2}");
Console.WriteLine($"Sold + left = {sold + left} (expected 70)");
Console.WriteLine($"Most couriers busy at once: {couriers.peakBusy} (limit 5)");

delegate void OrderReport(Order order, string result);