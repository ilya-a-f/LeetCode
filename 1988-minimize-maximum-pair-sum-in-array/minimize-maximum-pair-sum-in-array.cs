public class Solution
{
    public int MinPairSum(int[] nums)
    {
        var result = 0;
        Array.Sort(nums);

        for (var i = 0; i < nums.Length / 2; i++)
            result = Math.Max(result, nums[i] + nums[nums.Length - 1 - i]);

        return result;
    }
}