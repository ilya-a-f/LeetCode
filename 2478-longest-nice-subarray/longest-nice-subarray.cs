public class Solution
{
    public int LongestNiceSubarray(int[] nums)
    {
        var bits = 0;
        var result = 0;
        var maxLength = sizeof(int) * 8;

        for (var i = 0; i < nums.Length; i++, bits = 0)
        for (var j = i; j < nums.Length; j++)
        {
            if ((bits & nums[j]) != 0)
                break;

            bits |= nums[j];
            result = Math.Max(result, j - i + 1);
        }

        return result;
    }
}