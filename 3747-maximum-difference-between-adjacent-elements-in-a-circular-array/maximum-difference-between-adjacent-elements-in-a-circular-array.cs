public class Solution
{
    public int MaxAdjacentDistance(int[] nums)
    {
        var prev = nums[^1];
        var result = int.MinValue;

        foreach (var num in nums)
        {
            var diff = Math.Abs(num - prev);
            result = Math.Max(result, diff);
            prev = num;
        }

        return result;
    }
}