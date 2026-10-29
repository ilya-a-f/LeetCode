public class OrderManagementSystem
{
    record Order(int Id, string Type, int Price);
    readonly Dictionary<int, Order> orders = [];
    readonly Dictionary<int, HashSet<int>> buyPrices = [];
    readonly Dictionary<int, HashSet<int>> sellPrices = [];

    public void AddOrder(int orderId, string orderType, int price)
    {
        AddOrder(new Order(orderId, orderType, price));
    }

    public void ModifyOrder(int orderId, int newPrice)
    {
        var oldOrder = orders[orderId];
        RemoveOrder(oldOrder);

        var newOrder = oldOrder with { Price = newPrice };
        AddOrder(newOrder);
    }

    public void CancelOrder(int orderId)
    {
        RemoveOrder(orders[orderId]);
    }

    public int[] GetOrdersAtPrice(string orderType, int price)
    {
        var dict = GetPricesDict(orderType);
        return dict.GetValueOrDefault(price)?.ToArray() ?? [];
    }

    private void AddOrder(Order order)
    {
        var dict = GetPricesDict(order.Type);
        if (!dict.TryGetValue(order.Price, out var ids))
            dict[order.Price] = ids = new();

        orders.Add(order.Id, order);
        ids.Add(order.Id);
    }

    private void RemoveOrder(Order order)
    {
        var dict = GetPricesDict(order.Type);
        dict[order.Price].Remove(order.Id);
        orders.Remove(order.Id);
    }

    private Dictionary<int, HashSet<int>> GetPricesDict(string type)
    {
        return type switch
        {
            "buy"  => buyPrices,
            "sell" => sellPrices,
        };
    }
}