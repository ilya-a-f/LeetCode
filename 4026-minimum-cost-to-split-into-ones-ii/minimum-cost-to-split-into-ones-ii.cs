public class Solution
{
    public long MinCost(int n)
    {
        var result = 0L;
        var cache = new Dictionary<int, long>();
        return MinCostInternal(n);

        long MinCostInternal(int n)
        {
            if (n == 1)
                return 0L;

            if (cache.TryGetValue(n, out var cost))
                return cost;

            var n1 = n / 2;
            var n2 = (n + 1) / 2;
            cost = 1L * n1 * n2;
            cost += MinCostInternal(n1);
            cost += MinCostInternal(n2);            
            result += cost;
            return cache[n] = cost;
        }
    }
}