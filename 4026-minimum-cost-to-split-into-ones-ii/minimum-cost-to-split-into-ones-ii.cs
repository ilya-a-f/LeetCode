public class Solution
{
    static Dictionary<int, long> cache = new() {{ 1, 0L }};

    public long MinCost(int n)
    {
        if (cache.TryGetValue(n, out var cost))
            return cost;

        var n1 = n / 2;
        var n2 = (n + 1) / 2;
        cost = 1L * n1 * n2;
        cost += MinCost(n1);
        cost += MinCost(n2);
        return cache[n] = cost;
    }
}