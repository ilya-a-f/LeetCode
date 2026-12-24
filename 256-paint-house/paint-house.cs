public class Solution
{
    public int MinCost(int[][] costs)
    {
        var n = costs.Length;
        var c = costs[0].Length;
        var result = int.MaxValue;
        Span<int> prev = stackalloc int[c];
        Span<int> next = stackalloc int[c];

        for (var i = 0; i < n; i++)
        {
            next.CopyTo(prev);
            result = int.MaxValue;
            next.Fill(int.MaxValue);

            for (var j = 0; j < c; j++)
            for (var k = 0; k < c; k++)
            {
                if (j != k)
                {
                    next[j] = Math.Min(next[j], prev[k] + costs[i][j]);
                    result = Math.Min(result, next[j]);
                }
            }
        }

        return result;
    }
}