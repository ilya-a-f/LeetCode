public record Order(int Id, string Type, int Price);

public class OrderManagementSystem
{
    // order id -> order
    readonly Dictionary<int, Order> activeOrders = [];

    // price -> [buy order ids]
    readonly Dictionary<int, HashSet<int>> bidOrderBook = [];

    // price -> [sell order ids]
    readonly Dictionary<int, HashSet<int>> askOrderBook = [];

    public void AddOrder(int orderId, string orderType, int price)
    {
        AddOrder(new Order(orderId, orderType, price));
    }

    public void ModifyOrder(int orderId, int newPrice)
    {
        var oldOrder = activeOrders[orderId];
        RemoveOrder(oldOrder);

        var newOrder = oldOrder with { Price = newPrice };
        AddOrder(newOrder);
    }

    public void CancelOrder(int orderId)
    {
        RemoveOrder(activeOrders[orderId]);
    }

    public int[] GetOrdersAtPrice(string orderType, int price)
    {
        var book = GetOrderBook(orderType);
        var orderIds = book.GetValueOrDefault(price);
        return orderIds?.ToArray() ?? [];
    }

    private void AddOrder(Order order)
    {
        var book = GetOrderBook(order.Type);
        if (!book.TryGetValue(order.Price, out var orderIds))
            book[order.Price] = orderIds = new();

        activeOrders.Add(order.Id, order);
        orderIds.Add(order.Id);
    }

    private void RemoveOrder(Order order)
    {
        var book = GetOrderBook(order.Type);
        var orderIds = book[order.Price];
        orderIds.Remove(order.Id);

        if (orderIds.Count == 0)
            book.Remove(order.Price);

        activeOrders.Remove(order.Id);
    }

    private Dictionary<int, HashSet<int>> GetOrderBook(string type)
    {
        return type switch
        {
            "buy"  => bidOrderBook,
            "sell" => askOrderBook,
        };
    }
}