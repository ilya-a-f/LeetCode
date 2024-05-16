public class Solution
{
    public int[] FinalPrices(int[] prices)
    {
        var stack = new Stack<int>();
        var result = new int[prices.Length];

        for (var i = 0; i < prices.Length; i++)
        {
            result[i] = prices[i];

            while (stack.TryPeek(out var j) && prices[j] >= prices[i])
            {
                result[j] -= prices[i];
                stack.Pop();
            }

            stack.Push(i);
        }

        return result;
    }
}