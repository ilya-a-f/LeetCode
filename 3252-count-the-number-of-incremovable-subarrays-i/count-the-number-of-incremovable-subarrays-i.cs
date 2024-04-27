public class Solution
{
    public int IncremovableSubarrayCount(int[] nums)
    {
        var result = 0;

        for (var beg = 0; beg < nums.Length; beg++)
        for (var end = beg; end < nums.Length; end++)
        {
            var isInc = true;
            var prev = int.MinValue;

            for (var i = 0; isInc && i < nums.Length; i++)
                isInc &= i >= beg && i <= end || prev < (prev = nums[i]);

            result += isInc ? 1 : 0;
        }

        return result;
    }
}