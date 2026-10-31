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
            var min = Math.Max(0, i - k + 1);

            for (var j = i; j >= min; j--)
            {
                max = Math.Max(max, arr[j]);
                var sum = j > 0 ? dp[j - 1] : 0;
                sum += (i - j + 1) * max;
                dp[i] = Math.Max(dp[i], sum);
            }
        }

        return dp[^1];
    }
}