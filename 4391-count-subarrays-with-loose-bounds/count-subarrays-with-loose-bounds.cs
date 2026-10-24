public class Solution
{
    public long CountSubarrays(int[] nums, int minK, int maxK)
    {
        var length = 0;
        var result = 0L;

        foreach (var num in nums)
        {
            if (minK <= num && num <= maxK)
                length += 1;
            else
                length = 0;

            result += length;
        }

        return result;
    }
}