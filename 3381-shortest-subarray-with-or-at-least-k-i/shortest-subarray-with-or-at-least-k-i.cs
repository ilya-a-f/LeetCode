public class Solution
{
    public int MinimumSubarrayLength(int[] nums, int k)
    {
        var or = 0;
        var result = int.MaxValue;

        for (var i = 0; i < nums.Length; i++, or = 0)
        for (var j = i; j < nums.Length; j++)
        {
            var length = j - i + 1;

            if (length >= result)
                break;

            or |= nums[j];

            if (or >= k)
            {
                result = Math.Min(length, result);
                break;
            }
        }

        return result == int.MaxValue ? -1 : result;
    }
}