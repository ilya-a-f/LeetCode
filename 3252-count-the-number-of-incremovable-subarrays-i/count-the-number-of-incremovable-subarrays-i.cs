public class Solution
{
    public int IncremovableSubarrayCount(int[] nums)
    {
        var result = 0;

        for (var beg = 0; beg < nums.Length; beg++)
        for (var end = beg; end < nums.Length; end++)
        {
            var flag = true;
            var prev = int.MinValue;

            for (var i = 0; flag && i < nums.Length; i++)
                if (i < beg || i > end)
                    flag &= prev < (prev = nums[i]);

            result += flag ? 1 : 0;
        }

        return result;
    }
}