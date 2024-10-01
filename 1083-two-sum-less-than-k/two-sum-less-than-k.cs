public class Solution
{
    public int TwoSumLessThanK(int[] nums, int k)
    {
        Array.Sort(nums);

        var i = 0;
        var j = nums.Length - 1;
        var result = -1;

        while (i < j)
        {
            if (nums[i] + nums[j] >= k)
            {
                j -= 1;
            }
            else
            {
                result = Math.Max(result, nums[i] + nums[j]);
                i += 1;
            }
        }

        return result;
    }
}