public class Solution
{
    public int ResilientSubarray(int[] nums, int k)
    {
        var result = 0;

        for (int j = 0, i = 0; i < nums.Length; i++)
        {
            if (nums[i] % k != nums[j] % k)
                j = i;

            if (1L * (i - j) * nums[i] % k == 0)
                result = Math.Max(result, i - j + 1);
        }

        return result;
    }
}