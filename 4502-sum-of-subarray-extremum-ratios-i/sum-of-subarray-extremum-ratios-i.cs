public class Solution
{
    public double ExtremumRatioSum(int[] nums)
    {
        var result = 0d;

        for (var i = 0; i < nums.Length; i++)
        {
            var min = int.MaxValue;
            var max = int.MinValue;

            for (var j = i; j < nums.Length; j++)
            {
                min = Math.Min(min, nums[j]);
                max = Math.Max(max, nums[j]);
                result += 1d * max / min;
            }
        }

        return result;
    }
}