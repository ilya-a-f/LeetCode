public class Solution
{
    public int MaxSumAfterPartitioning(int[] arr, int k)
    {
        var n = arr.Length;
        var dp = new int[n];
        Array.Fill(dp, int.MinValue);
        MaxSum(n - 1);
        return dp[n - 1];

        int MaxSum(int index)
        {
            if (index < 0)
                return 0;

            if (dp[index] != int.MinValue)
                return dp[index];

            var max = 0;
            var min = Math.Max(0, index - k + 1);

            for (var i = index; i >= min; i--)
            {
                var sum = MaxSum(i - 1);
                max = Math.Max(max, arr[i]);
                sum += (index - i + 1) * max;
                dp[index] = Math.Max(dp[index], sum);
            }

            return dp[index];
        }
    }
}