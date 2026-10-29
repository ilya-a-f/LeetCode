public class OrderManagementSystem
{
    record Order(int Id, string Type, int Price);
    readonly Dictionary<int, Order> ordersDict = [];
    readonly Dictionary<int, HashSet<int>> buyPricesDict = [];
    readonly Dictionary<int, HashSet<int>> sellPricesDict = [];
    
    public void AddOrder(int orderId, string orderType, int price)
    {
        AddOrder(new Order(orderId, orderType, price));
    }

    public void ModifyOrder(int orderId, int newPrice)
    {
        var oldOrder = ordersDict[orderId];
        RemoveOrder(oldOrder);

        var newOrder = oldOrder with { Price = newPrice };
        AddOrder(newOrder);
    }
    
    public void CancelOrder(int orderId)
    {
        RemoveOrder(ordersDict[orderId]);
    }

    public int[] GetOrdersAtPrice(string orderType, int price)
    {
        var dict = orderType switch
        {
            "buy" => buyPricesDict,
            "sell" => sellPricesDict,
        };

        if (!dict.TryGetValue(price, out var orders))
            return [];

        return orders.ToArray();
    }

    private void AddOrder(Order order)
    {
        var dict = order.Type switch
        {
            "buy" => buyPricesDict,
            "sell" => sellPricesDict,
        };

        if (!dict.TryGetValue(order.Price, out var orders))
            dict[order.Price] = orders = new();

        ordersDict.Add(order.Id, order);
        orders.Add(order.Id);
    }

    private void RemoveOrder(Order order)
    {
        var dict = order.Type switch
        {
            "buy" => buyPricesDict,
            "sell" => sellPricesDict,
        };

        dict[order.Price].Remove(order.Id);
        ordersDict.Remove(order.Id);
    }
}