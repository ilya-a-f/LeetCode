public class Solution
{
    public int MaxAdjacentDistance(int[] nums)
    {
        var result = 0;
        var prev = nums[^1];

        foreach (var num in nums)
        {
            var diff = Math.Abs(num - prev);
            result = Math.Max(result, diff);
            prev = num;
        }

        return result;
    }
}