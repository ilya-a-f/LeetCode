public class StockSpanner
{
    int currDay = 0;
    Stack<(int Price, int Day)> prices = [];

    public StockSpanner()
    {
        prices.Push((int.MaxValue, -1));
    }

    public int Next(int price)
    {
        while (prices.Peek().Price <= price)
            prices.Pop();

        var peekDay = prices.Peek().Day;
        prices.Push((price, currDay));
        return currDay++ - peekDay;
    }
}