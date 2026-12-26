public class Solution
{
    public int Change(int amount, int[] coins)
    {
        var m = amount + 1;
        var n = coins.Length;
        var dp = new int[m, n];

        for (var i = 0; i < m; i++)
        for (var j = 0; j < n; j++)
            dp[i, j] = i == 0 ? 1 : -1;

        return Search(amount, 0);

        int Search(int rest, int index)
        {
            if (dp[rest, index] != -1)
                return dp[rest, index];

            var result = 0;

            if (index + 1 < n)
                result += Search(rest, index + 1);

            if (rest - coins[index] >= 0)
                result += Search(rest - coins[index], index);

            return dp[rest, index] = result;
        }
    }
}