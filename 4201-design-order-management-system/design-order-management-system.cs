public class OrderManagementSystem
{
    record struct OrderId(int Id);
    record Order(OrderId Id, string Type, int Price);
    readonly Dictionary<OrderId, Order> allOrders = [];
    readonly Dictionary<int, HashSet<OrderId>> buyPrices = [];
    readonly Dictionary<int, HashSet<OrderId>> sellPrices = [];

    public void AddOrder(int orderId, string orderType, int price)
    {
        var id = new OrderId(orderId);
        AddOrder(new Order(id, orderType, price));
    }

    public void ModifyOrder(int orderId, int newPrice)
    {
        var id = new OrderId(orderId);
        var oldOrder = allOrders[id];
        RemoveOrder(oldOrder);

        var newOrder = oldOrder with { Price = newPrice };
        AddOrder(newOrder);
    }

    public void CancelOrder(int orderId)
    {
        var id = new OrderId(orderId);
        RemoveOrder(allOrders[id]);
    }

    public int[] GetOrdersAtPrice(string orderType, int price)
    {
        var dict = GetPricesDict(orderType);
        var orders = dict.GetValueOrDefault(price) ?? [];
        return orders.Select(o => o.Id).ToArray();
    }

    private void AddOrder(Order order)
    {
        var dict = GetPricesDict(order.Type);
        if (!dict.TryGetValue(order.Price, out var ids))
            dict[order.Price] = ids = new();

        allOrders.Add(order.Id, order);
        ids.Add(order.Id);
    }

    private void RemoveOrder(Order order)
    {
        var dict = GetPricesDict(order.Type);
        dict[order.Price].Remove(order.Id);
        allOrders.Remove(order.Id);
    }

    private Dictionary<int, HashSet<OrderId>> GetPricesDict(string type)
    {
        return type switch
        {
            "buy"  => buyPrices,
            "sell" => sellPrices,
        };
    }
}