public class Solution
{
    public int[] FinalPrices(int[] prices)
    {
        var stack = new Stack<int>();
        var result = new int[prices.Length];

        for (var i = 0; i < prices.Length; i++)
        {
            result[i] = prices[i];

            while (stack.Any() && prices[stack.Peek()] >= prices[i])
            {
                var j = stack.Pop();
                result[j] -= prices[i];
            }

            stack.Push(i);
        }

        return result;
    }
}