public class Solution
{
    public long MinCost(int[] nums)
    {
        var n = nums.Length;
        var result = long.MaxValue;
        var beg = nums[ 0] == nums[ 1] ? 0 : 1;
        var end = nums[^1] == nums[^2] ? n : n - 1;

        for (int j = beg, i = 1; i < end; i++)
        {
            if (i + 1 == n || nums[i] != nums[i + 1])
            {
                var prefix = 1L * nums[i] * j;
                var suffix = 1L * nums[i] * (n - i - 1);
                result = Math.Min(result, prefix + suffix);
                j = i + 1;
            }
        }

        return result;
    }
}