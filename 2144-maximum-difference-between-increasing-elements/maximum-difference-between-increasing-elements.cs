public class Solution
{
    public int MaximumDifference(int[] nums)
    {
        var min = int.MaxValue;
        var result = -1;

        foreach (var num in nums)
        {
            var diff = num - min;
            if (diff > 0)
                result = Math.Max(result, diff);
            min = Math.Min(min, num);
        }

        return result;
    }
}