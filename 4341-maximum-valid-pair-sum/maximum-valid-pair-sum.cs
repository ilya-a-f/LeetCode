public class Solution
{
    public int MaxValidPairSum(int[] nums, int k)
    {
        var maxPair = 0;
        var maxFirst = 0;

        for (var j = k; j < nums.Length; j++)
        {
            maxFirst = Math.Max(maxFirst, nums[j - k]);
            maxPair = Math.Max(maxPair, maxFirst + nums[j]);
        }

        return maxPair;
    }
}