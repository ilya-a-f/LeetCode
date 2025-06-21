public class Solution
{
    public int LongestNiceSubarray(int[] nums)
    {
        var result = 0;
        var setBits = 0;

        for (int left = 0, right = 0; right < nums.Length; right++)
        {
            while ((setBits & nums[right]) != 0)
                setBits ^= nums[left++];

            result = Math.Max(result, right - left + 1);
            setBits |= nums[right];
        }

        return result;
    }
}