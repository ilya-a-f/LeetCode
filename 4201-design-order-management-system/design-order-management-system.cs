public class OrderManagementSystem
{
    record Order(int Id, string Type, int Price);
    Dictionary<int, Order> ordersDict = [];
    Dictionary<int, HashSet<Order>> pricesDict = [];

    private void AddOrderToPrices(Order order)
    {
        if (!pricesDict.TryGetValue(order.Price, out var orders))
            pricesDict[order.Price] = orders = new();

        orders.Add(order);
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
        var oldPrice = oldOrder.Price;
        var newOrder = oldOrder with { Price = newPrice };
        pricesDict[oldPrice].Remove(oldOrder);
        ordersDict[orderId] = newOrder;
        AddOrderToPrices(newOrder);
    }
    
    public void CancelOrder(int orderId)
    {
        var order = ordersDict[orderId];
        var price = order.Price;
        ordersDict.Remove(orderId);
        pricesDict[price].Remove(order);
    }

    public int[] GetOrdersAtPrice(string orderType, int price)
    {
        if (!pricesDict.TryGetValue(price, out var orders))
            return [];

        return orders
            .Where(o => o.Type == orderType)
            .Select(o => o.Id)
            .ToArray();
    }
}