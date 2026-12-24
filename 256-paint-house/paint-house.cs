public class Solution
{
    public int MinCost(int[][] costs)
    {
        var n = costs.Length;
        var dp = new int[n][];

        for (var i = 0; i < n; i++)
            dp[i] = [int.MaxValue, int.MaxValue, int.MaxValue];

        var op0 = Search(0, 0);
        var op1 = Search(0, 1);
        var op2 = Search(0, 2);
        return Math.Min(op0, Math.Min(op1, op2));

        int Search(int index, int color)
        {
            if (index == n)
                return 0;

            if (dp[index][color] != int.MaxValue)
                return dp[index][color];

            var cost = costs[index][color];
            var op0 = color != 0 ? Search(index + 1, 0) : int.MaxValue;
            var op1 = color != 1 ? Search(index + 1, 1) : int.MaxValue;
            var op2 = color != 2 ? Search(index + 1, 2) : int.MaxValue;
            return dp[index][color] = Math.Min(op0, Math.Min(op1, op2)) + cost;
        }
    }
}