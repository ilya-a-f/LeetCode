public class Solution
{
    public int TwoSumLessThanK(int[] nums, int k)
    {
        Array.Sort(nums);

        var result = -1;
        var i = 0;
        var j = nums.Length - 1;

        while (i < j)
        {
            if (nums[i] + nums[j] >= k)
            {
                j -= 1;
                continue;
            }

            result = Math.Max(result, nums[i] + nums[j]);
            i += 1;
        }

        return result;
    }
}