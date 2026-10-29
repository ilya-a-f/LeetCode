public class OrderManagementSystem
{
    record Order(int Id, string Type, int Price);
    readonly Dictionary<int, Order> ordersDict = [];
    readonly Dictionary<int, HashSet<Order>> buyPricesDict = [];
    readonly Dictionary<int, HashSet<Order>> sellPricesDict = [];

    private void AddOrderToPrices(Order order)
    {
        var dict = order.Type switch
        {
            "buy" => buyPricesDict,
            "sell" => sellPricesDict,
        };

        if (!dict.TryGetValue(order.Price, out var orders))
            dict[order.Price] = orders = new();

        orders.Add(order);
    }

    private void RemoveOrderFromPrices(Order order)
    {
        var dict = order.Type switch
        {
            "buy" => buyPricesDict,
            "sell" => sellPricesDict,
        };

        dict[order.Price].Remove(order);
    }
    
    public void AddOrder(int orderId, string orderType, int price)
    {
        var order = new Order(orderId, orderType, price);
        ordersDict.Add(orderId, order);
        AddOrderToPrices(order);
    }

    public void ModifyOrder(int orderId, int newPrice)
    {
        var oldOrder = ordersDict[orderId];
        RemoveOrderFromPrices(oldOrder);

        var newOrder = oldOrder with { Price = newPrice };
        ordersDict[orderId] = newOrder;
        AddOrderToPrices(newOrder);
    }
    
    public void CancelOrder(int orderId)
    {
        var order = ordersDict[orderId];
        RemoveOrderFromPrices(order);
        ordersDict.Remove(orderId);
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

        return orders.Select(o => o.Id).ToArray();
    }
}