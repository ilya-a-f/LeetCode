public class Solution
{
    public int PeakValleyDifference(int[] nums)
    {
        var result = 0;
        var n = nums.Length;

        for (var i = 0; i < n; i++)
        {
            if (IsPeak(i))
                result += nums[i];

            if (IsValley(i))
                result -= nums[i];
        }

        return result;

        bool IsPeak(int i) =>
            0 < i && i < n - 1 &&
            nums[i] > nums[i - 1] &&
            nums[i] > nums[i + 1];

        bool IsValley(int i) =>
            0 < i && i < n - 1 &&
            nums[i] < nums[i - 1] &&
            nums[i] < nums[i + 1];
    }
}