public record Order(int Id, string Type, int Price);

public class OrderManagementSystem
{
    // order id -> order
    readonly Dictionary<int, Order> active = [];

    // price -> [buy order ids]
    readonly Dictionary<int, HashSet<int>> bidOrderBook = [];

    // price -> [sell order ids]
    readonly Dictionary<int, HashSet<int>> askOrderBook = [];

    public void AddOrder(int orderId, string orderType, int price)
    {
        InsertOrder(new Order(orderId, orderType, price));
    }

    public void ModifyOrder(int orderId, int newPrice)
    {
        var oldOrder = active[orderId];
        RemoveOrder(oldOrder);

        var newOrder = oldOrder with { Price = newPrice };
        InsertOrder(newOrder);
    }

    public void CancelOrder(int orderId)
    {
        RemoveOrder(active[orderId]);
    }

    public int[] GetOrdersAtPrice(string orderType, int price)
    {
        var book = GetOrderBook(orderType);
        var orderIds = book.GetValueOrDefault(price);
        return orderIds?.ToArray() ?? [];
    }

    private Dictionary<int, HashSet<int>> GetOrderBook(string type)
    {
        return type switch
        {
            "buy"  => bidOrderBook,
            "sell" => askOrderBook,
        };
    }

    private void InsertOrder(Order order)
    {
        var book = GetOrderBook(order.Type);
        if (!book.TryGetValue(order.Price, out var orderIds))
            book[order.Price] = orderIds = new();

        active.Add(order.Id, order);
        orderIds.Add(order.Id);
    }

    private void RemoveOrder(Order order)
    {
        var book = GetOrderBook(order.Type);
        var orderIds = book[order.Price];
        orderIds.Remove(order.Id);
        active.Remove(order.Id);

        if (orderIds.Count == 0)
            book.Remove(order.Price);
    }
}