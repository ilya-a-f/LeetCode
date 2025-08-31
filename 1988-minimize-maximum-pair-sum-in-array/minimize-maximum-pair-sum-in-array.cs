public class Solution
{
    public int MinPairSum(int[] nums)
    {
        var result = 0;
        Array.Sort(nums);

        for (var i = 0; i < nums.Length / 2; i++)
        {
            var j = nums.Length - i - 1;
            var sum = nums[i] + nums[j];
            result = Math.Max(result, sum);
        }

        return result;
    }
}