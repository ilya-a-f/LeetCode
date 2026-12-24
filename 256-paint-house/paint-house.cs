public class Solution
{
    public int MinCost(int[][] costs)
    {
        var n = costs.Length;
        var nc = costs[0].Length;
        var result = int.MaxValue;
        Span<int> prev = stackalloc int[nc];
        Span<int> curr = stackalloc int[nc];

        for (var i = 0; i < n; i++)
        {
            curr.CopyTo(prev);
            result = int.MaxValue;
            curr.Fill(int.MaxValue);

            for (var c = 0; c < nc; c++)
            for (var p = 0; p < nc; p++)
            {
                if (c != p)
                {
                    var cost = prev[p] + costs[i][c];
                    curr[c] = Math.Min(curr[c], cost);
                    result = Math.Min(result, curr[c]);
                }
            }
        }

        return result;
    }
}