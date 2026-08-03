public class Solution
{
    public int MaxValidPairSum(int[] nums, int k)
    {
        var pair = 0;
        var first = 0;

        for (var j = k; j < nums.Length; j++)
        {
            first = Math.Max(first, nums[j - k]);
            pair = Math.Max(pair, first + nums[j]);
        }

        return pair;
    }
}