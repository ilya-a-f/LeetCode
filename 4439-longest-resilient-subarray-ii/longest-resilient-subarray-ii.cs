public class Solution
{
    public int ResilientSubarray(int[] nums, int k)
    {
        var result = 0;

        for (int beg = 0, end = 0; end < nums.Length; end++)
        {
            if (nums[beg] % k != nums[end] % k)
                beg = end;

            if (1L * (end - beg) * nums[end] % k == 0)
                result = Math.Max(result, end - beg + 1);
        }

        return result;
    }
}