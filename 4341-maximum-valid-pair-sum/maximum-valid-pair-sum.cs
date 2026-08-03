public class Solution
{
    public int MaxValidPairSum(int[] nums, int k)
    {
        var res = 0;
        var max = 0;

        for (var i = k; i < nums.Length; i++)
        {
            max = Math.Max(max, nums[i - k]);
            res = Math.Max(res, nums[i] + max);
        }

        return res;
    }
}