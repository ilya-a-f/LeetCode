public class Solution
{
    public int MinCost(int[][] costs)
    {
        var n = costs.Length;
        var c = costs[0].Length;
        var result = int.MaxValue;
        Span<int> prev = stackalloc int[c];
        Span<int> curr = stackalloc int[c];

        for (var i = 0; i < n; i++)
        {
            curr.CopyTo(prev);
            result = int.MaxValue;
            curr.Fill(int.MaxValue);

            for (var j = 0; j < c; j++)
            for (var k = 0; k < c; k++)
            {
                if (j != k)
                {
                    var cost = prev[k] + costs[i][j];
                    curr[j] = Math.Min(curr[j], cost);
                    result = Math.Min(result, curr[j]);
                }
            }
        }

        return result;
    }
}