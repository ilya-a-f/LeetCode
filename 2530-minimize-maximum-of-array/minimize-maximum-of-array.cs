public class Solution
{
    public int MinimizeArrayValue(int[] nums)
    {
        var left = int.MaxValue;
        var right = int.MinValue;

        foreach (var num in nums)
        {
            left = Math.Min(num, left);
            right = Math.Max(num, right);
        }

        while (left <= right)
        {
            var overflow = 0L;
            var max = left + (right - left) / 2;

            for (var i = 1; i <= nums.Length; i++)
                overflow = Math.Max(0, nums[^i] + overflow - max);

            if (overflow == 0)
                right = max - 1;
            else
                left = max + 1;
        }

        return left;
    }
}