public class Solution
{
    public int MinOperations(int[] nums, int sum)
    {
        var dp = new int[sum + 1];
        Array.Fill(dp, int.MaxValue);
        dp[sum] = 0;

        for (var i = 0; i < nums.Length; i++)
        {
            var operations = GetOperations(nums[i]);

            for (var r = 0; r <= sum; r++)
            {
                if (dp[r] != int.MaxValue)
                {
                    foreach (var (x, cost) in operations)
                    {
                        if (r >= x && dp[r - x] > dp[r] + cost)
                            dp[r - x] = dp[r] + cost;
                    }
                }
            }
        }

        return dp[0] != int.MaxValue ? dp[0] : -1;

        KeyValuePair<int, int>[] GetOperations(int num)
        {
            var dict = new Dictionary<int, int>();
            TryAddMultiplications(num, ops: 0);

            for (var ops = 0; num > 0; num /= 2, ops++)
                TryAddMultiplications(num, ops);

            return dict.ToArray();

            void TryAddMultiplications(int num, int ops)
            {
                while (num <= sum && dict.TryAdd(num, ops))
                {
                    num *= 2;
                    ops += 1;
                }
            }
        }
    } 
}