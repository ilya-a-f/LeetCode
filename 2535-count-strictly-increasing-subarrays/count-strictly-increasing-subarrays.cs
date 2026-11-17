public class Solution
{
    public long CountSubarrays(int[] nums)
    {
        var length = 0;
        var result = 0L;

        for (var i = 0; i < nums.Length; i++)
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