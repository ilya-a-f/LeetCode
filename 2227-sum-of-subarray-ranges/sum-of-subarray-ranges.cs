public class Solution
{
    public long SubArrayRanges(int[] nums)
    {
        var result = 0L;

        for (var i = 0; i < nums.Length; i++)
        {
            var min = int.MaxValue;
            var max = int.MinValue;

            for (var j = i; j < nums.Length; j++)
            {
                min = Math.Min(nums[j], min);
                max = Math.Max(nums[j], max);
                result += max - min;
            }
        }

        return result;
    }
}