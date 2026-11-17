public class Solution
{
    public long CountSubarrays(int[] nums)
    {
        var result = 0L;

        for (int i = 1, j = 0; i <= nums.Length; i++)
        {
            if (i == nums.Length || nums[i] <= nums[i - 1])
            {            
                long length = i - j;
                result += length++ * length / 2;
                j = i;
            }
        }

        return result;
    }
}