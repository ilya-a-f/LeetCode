public class Solution
{
    public long MinCost(int[] nums)
    {
        var n = nums.Length;
        var result = long.MaxValue;

        for (long beg = 0, end = 0; end < n; end++)
        {
            if (end + 1 == n || nums[end] != nums[end + 1])
            {
                if (end > 0 && beg < n - 1)
                {
                    var prefix = nums[beg] * beg;
                    var suffix = nums[end] * (n - end - 1);
                    result = Math.Min(result, prefix + suffix);
                }

                beg = end + 1;
            }
        }

        return result;
    }
}