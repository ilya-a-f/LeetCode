public class Solution
{
    public int LongestNiceSubarray(int[] nums)
    {
        var result = 0;
        var setBits = 0;

        for (var i = 0; i < nums.Length; i++, setBits = 0)
        for (var j = i; j < nums.Length; j++)
        {
            if ((setBits & nums[j]) != 0)
                break;

            setBits |= nums[j];
            result = Math.Max(result, j - i + 1);
        }

        return result;
    }
}