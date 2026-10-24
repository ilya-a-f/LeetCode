public class Solution
{
    public long CountSubarrays(int[] nums, int minK, int maxK)
    {
        var result = 0L;

        for (int i = 0, j = 0; i < nums.Length; i++)
        {
            if (nums[i] < minK || nums[i] > maxK)
                j = i + 1;

            result += i - j + 1;
        }

        return result;
    }
}