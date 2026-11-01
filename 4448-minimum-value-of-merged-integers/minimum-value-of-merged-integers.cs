public class Solution
{
    public int MinMergedInteger(int[] nums)
    {
        var result = int.MaxValue;

        for (var i = 0; i < nums.Length; i += 2)
        {
            var power10 = 1;
            var tmp = nums[i + 1];

            while (tmp > 0)
            {
                power10 *= 10;
                tmp /= 10;
            }

            var merged = nums[i] * power10 + nums[i + 1];
            result = Math.Min(result, merged);
        }

        return result;
    }
}