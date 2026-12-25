public class Solution
{
    public long MinCost(int[] nums)
    {
        var n = nums.Length;
        var result = long.MaxValue;

        for (int j = 0, i = 0; i < n; i++)
        {
            if (i + 1 == n || nums[i] != nums[i + 1])
            {
                if (i > 0 && j < n - 1)
                {
                    var prefix = 1L * nums[i] * j;
                    var suffix = 1L * nums[i] * (n - i - 1);
                    result = Math.Min(result, prefix + suffix);
                }

                j = i + 1;
            }
        }

        return result;
    }
}