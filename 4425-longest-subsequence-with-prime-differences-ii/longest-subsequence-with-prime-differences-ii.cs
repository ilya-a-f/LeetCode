public class Solution
{
    const int MaxN = 10_000_000;
    static BitArray IsPrime = new BitArray(MaxN + 1);

    static Solution()
    {
        var sqrt = Math.Sqrt(MaxN);
        IsPrime.SetAll(true);
        IsPrime[0] = false;
        IsPrime[1] = false;

        for (var i = 2; i <= sqrt; i++)
        {
            if (!IsPrime[i])
                continue;

            for (var j = i * i; j <= MaxN; j += i)
                IsPrime[j] = false;
        }
    }

    public int LongestGoodSubsequence(int[] nums)
    {
        var result = 0;
        var n = nums.Length;
        var dp = new int[n];
        Array.Fill(dp, 1);

        for (var i = 0; i < n; i++)
        for (var j = 0; j < i; j++)
        {
            var diff = Math.Abs(nums[i] - nums[j]);
            if (dp[i] < dp[j] + 1 && IsPrime[diff])
                dp[i] = dp[j] + 1;
            
            result = Math.Max(dp[i], result);
        }

        return result;
    }
}