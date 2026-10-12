public class Solution
{
    public int ResilientSubarray(int[] nums, int k)
    {
        var result = 0;

        for (int beg = 0, end = 0; end < nums.Length; end++)
        {
            if (nums[end] % k != nums[beg] % k)
                beg = end;

            if (1L * nums[end] * (end - beg) % k == 0)
                result = Math.Max(result, end - beg + 1);
        }

        return result;
    }
}