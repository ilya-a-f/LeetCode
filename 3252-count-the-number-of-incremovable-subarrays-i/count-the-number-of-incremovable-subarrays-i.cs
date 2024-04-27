public class Solution
{
    public int IncremovableSubarrayCount(int[] nums)
    {
        var count = 0;

        for (var beg = 0; beg < nums.Length; beg++)
        for (var end = beg; end < nums.Length; end++)
        {
            var isInc = true;
            var prev = int.MinValue;

            for (var i = 0; isInc && i < nums.Length; i++)
                isInc &= i >= beg && i <= end || prev < (prev = nums[i]);

            count += isInc ? 1 : 0;
        }

        return count;
    }
}