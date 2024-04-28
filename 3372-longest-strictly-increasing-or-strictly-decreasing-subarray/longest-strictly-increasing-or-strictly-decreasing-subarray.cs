public class Solution
{
    public int LongestMonotonicSubarray(int[] nums)
    {
        var maxIncreasing = 0;
        var maxDecreasing = 0;
        var curIncreasing = 0;
        var curDecreasing = 0;

        var prev = null as int?;

        foreach (var curr in nums)
        {
            curIncreasing = curr > prev ? curIncreasing + 1 : 1;
            curDecreasing = curr < prev ? curDecreasing + 1 : 1;
            maxIncreasing = Math.Max(curIncreasing, maxIncreasing);
            maxDecreasing = Math.Max(curDecreasing, maxDecreasing);
            prev = curr;
        }

        return Math.Max(maxIncreasing, maxDecreasing);
    }
}