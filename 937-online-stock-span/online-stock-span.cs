public class StockSpanner
{
    int currentDay = 0;
    Stack<(int Price, int Day)> prices = [];

    public StockSpanner()
    {
        prices.Push((int.MaxValue, 0));
    }
    
    public int Next(int price)
    {
        while (prices.TryPeek(out var peek) &&
            peek.Price <= price)
            prices.Pop();

        currentDay += 1;
        var span = currentDay - prices.Peek().Day;
        prices.Push((price, currentDay));
        return span;
    }
}

/**
 * Your StockSpanner object will be instantiated and called as such:
 * StockSpanner obj = new StockSpanner();
 * int param_1 = obj.Next(price);
 */