public class Solution
{
    public long MaxStrength(int[] nums)
    {
        var n = nums.Length;
        var result = long.MinValue;

        for (var i = 1; i < (1 << n); i++)
        {
            var strength = 1L;

            for (var mask = i; mask > 0;)
            {
                var student = int.TrailingZeroCount(mask);
                strength *= nums[student];
                mask ^= 1 << student;
            }

            result = Math.Max(result, strength);
        }

        return result;
    }
}