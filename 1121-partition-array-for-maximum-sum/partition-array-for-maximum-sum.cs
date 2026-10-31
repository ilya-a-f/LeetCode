public class Solution
{
    public int MaxSumAfterPartitioning(int[] arr, int k)
    {
        var n = arr.Length;
        var dp = new int[n];
        Array.Fill(dp, int.MinValue);

        for (var i = 0; i < n; i++)
        {
            var max = 0;
            var start = Math.Max(0, i - k + 1);

            for (var j = i; j >= start; j--)
            {
                max = Math.Max(arr[j], max);
                var sum = (i - j + 1) * max;
                var pre = j > 0 ? dp[j - 1] : 0;
                dp[i] = Math.Max(dp[i], sum + pre);
            }
        }

        return dp[^1];
    }
}