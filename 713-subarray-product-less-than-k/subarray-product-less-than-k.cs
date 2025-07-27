public class Solution
{
    public int NumSubarrayProductLessThanK(int[] nums, int k)
    {
        var result = 0;
        var product = 1;

        if (k == 0)
            return 0;

        for (int beg = 0, end = 0; end < nums.Length; end++)
        {
            product *= nums[end];

            while (product >= k && beg <= end)
                product /= nums[beg++];
            
            result += end - beg + 1;
        }

        return result;
    }
}