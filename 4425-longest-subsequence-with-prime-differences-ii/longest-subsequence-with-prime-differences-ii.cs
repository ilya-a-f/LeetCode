public class Solution
{
    const int MaxN = 10_000_000;
    static BitArray primes = new BitArray(MaxN + 1);
  
    static Solution()
    {
        var sqrt = Math.Sqrt(MaxN);
        primes.SetAll(true);
        primes[0] = false;
        primes[1] = false;

        for (var i = 2; i <= MaxN; i++)
        { 
            if (!primes[i] || i > sqrt)
                continue;
  
            for (var j = i * i; j < MaxN; j += i)
                primes[j] = false;
        }
    }

    public bool IsPrime(int num) => primes[num];

    public int LongestGoodSubsequence(int[] nums)
    {
        var n = nums.Length;
        var dp = new int[n];
        Array.Fill(dp, 1);

        for (var i = 0; i < n; i++)
        for (var j = 0; j < i; j++)
        {
            if (IsPrime(Math.Abs(nums[i] - nums[j])))
                dp[i] = Math.Max(dp[i], dp[j] + 1);
        }

        return dp.Max();
    }
}