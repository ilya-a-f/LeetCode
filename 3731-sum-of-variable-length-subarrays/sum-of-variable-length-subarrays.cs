public class Solution
{
    public int SubarraySum(int[] nums)
    {
        var result = 0;
        var sums = new int[nums.Length + 1];

        for (var i = 0; i < nums.Length; i++)
        {
            var j = Math.Max(0, i - nums[i]);
            sums[i + 1] = sums[i] + nums[i];
            result += sums[i + 1] - sums[j];
        }

        return result;
    }
}