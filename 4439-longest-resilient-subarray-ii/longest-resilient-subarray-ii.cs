public class Solution
{
    public int ResilientSubarray(int[] nums, int k)
    {
        int length = 1, result = 1;

        for (var i = 1; i < nums.Length; i++)
        {
            if (nums[i] % k != nums[i - 1] % k)
                length = 0;

            if (1L * length++ * nums[i] % k == 0)
                result = Math.Max(result, length);
        }

        return result;
    }
}