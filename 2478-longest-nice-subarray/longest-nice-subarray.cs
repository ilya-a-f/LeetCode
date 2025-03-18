public class Solution
{
    public int LongestNiceSubarray(int[] nums)
    {
        var bits = 0;
        var result = 0;

        for (var i = 0; i < nums.Length; i++, bits = 0)
        for (var j = i; j < nums.Length && (bits & nums[j]) == 0; j++)
        {
            bits |= nums[j];
            result = Math.Max(result, j - i + 1);
        }

        return result;
    }
}