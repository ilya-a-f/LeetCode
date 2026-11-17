public class Solution
{
    public long CountSubarrays(int[] nums)
    {
        var result = 0L;

        for (int i = 0, length = 0; i < nums.Length; i++)
        {
            if (i == 0 || nums[i] > nums[i - 1])
                length += 1;
            else
                length = 1;

            result += length;
        }

        return result;
    }
}