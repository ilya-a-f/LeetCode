public class Solution
{
    public int MinCost(int[][] costs)
    {
        var n = costs.Length;
        var cache = new Dictionary<(int, int), int>();
        var op0 = Search(0, 0);
        var op1 = Search(0, 1);
        var op2 = Search(0, 2);
        return Math.Min(op0, Math.Min(op1, op2));

        int Search(int index, int color)
        {
            if (index == n)
                return 0;

            var key = (index, color);
            if (cache.TryGetValue(key, out var result))
                return result;

            var cost = costs[index][color];
            var op0 = color != 0 ? Search(index + 1, 0) : int.MaxValue;
            var op1 = color != 1 ? Search(index + 1, 1) : int.MaxValue;
            var op2 = color != 2 ? Search(index + 1, 2) : int.MaxValue;
            return cache[key] = Math.Min(op0, Math.Min(op1, op2)) + cost;
        }
    }
}