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
            var mid = left + (right - left) / 2;

            if (CheckMaximum(mid))
                right = mid - 1;
            else
                left = mid + 1;
        }

        return left;

        bool CheckMaximum(int max)
        {
            var overflow = 0L;

            for (var i = 1; i <= nums.Length; i++)
                overflow = Math.Max(0, nums[^i] + overflow - max);

            return overflow == 0;
        }
    }
}