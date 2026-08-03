public class Solution
{
    public int MaxValidPairSum(int[] nums, int k)
    {
        var result = 0;
        var first = 0;

        for (var i = k; i < nums.Length; i++)
        {
            first = Math.Max(first, nums[i - k]);
            result = Math.Max(result, first + nums[i]);
        }

        return result;        
    }
}