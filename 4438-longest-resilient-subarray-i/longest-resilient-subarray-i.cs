public class Solution
{
    public int ResilientSubarray(int[] nums, int k)
    {
        int length = 1, maxLength = 1;

        for (var i = 1; i < nums.Length; i++)
        {
            if (nums[i] % k == nums[i - 1] % k)
                length += 1;
            else
                length = 1;

            if (1L * (length - 1) * nums[i] % k == 0)
                maxLength = Math.Max(length, maxLength);
        }

        return maxLength;
    }
}