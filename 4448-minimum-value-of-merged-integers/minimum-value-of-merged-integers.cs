public class Solution
{
    public int MinMergedInteger(int[] nums)
    {
        var result = int.MaxValue;

        for (var i = 0; i < nums.Length; i += 2)
        {
            var digits = (int)Math.Log10(nums[i + 1]);
            var power10 = (int)Math.Pow(10, digits + 1);
            var merged = nums[i] * power10 + nums[i + 1];
            result = Math.Min(result, merged);
        }

        return result;
    }
}