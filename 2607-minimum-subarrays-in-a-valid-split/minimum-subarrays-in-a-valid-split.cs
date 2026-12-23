public class Solution
{
    public int ValidSubarraySplit(int[] nums)
    {
        var dp = new int[nums.Length];
        Array.Fill(dp, int.MaxValue);
        var ans = Split(nums.Length - 1);
        return ans == int.MaxValue ? -1 : ans;

        int Split(int index)
        {
            if (index < 0)
                return 0;
            
            if (dp[index] != int.MaxValue)
                return dp[index];

            for (var i = 0; i <= index; i++)
            {
                if (GCD(nums[i], nums[index]) > 1)
                {
                    var split = Split(i - 1);
                    if (split != int.MaxValue)
                        dp[index] = Math.Min(dp[index], split + 1);
                }
            }

            return dp[index];
        }
    }

    int GCD(int a, int b)
    {
        while (b != 0)
            (a, b) = (b, a % b);
        
        return a;
    }
}