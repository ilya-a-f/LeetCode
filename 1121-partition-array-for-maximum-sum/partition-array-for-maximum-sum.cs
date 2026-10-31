public class Solution
{
    public int MaxSumAfterPartitioning(int[] arr, int k)
    {
        var n = arr.Length;
        var dp = new int[n];
        Array.Fill(dp, int.MinValue);

        for (var index = 0; index < n; index++)
        {
            var max = 0;
            var min = Math.Max(0, index - k + 1);

            for (var i = index; i >= min; i--)
            {
                max = Math.Max(max, arr[i]);
                var sum = i > 0 ? dp[i - 1] : 0;
                sum += (index - i + 1) * max;
                dp[index] = Math.Max(dp[index], sum);
            }
        }

        return dp[^1];
    }
}