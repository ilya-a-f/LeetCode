public class Solution
{
    public int SubarraySum(int[] nums, int k)
    {
        var sums = new int[nums.Length + 1];

        for (var i = 0; i < nums.Length; i++)
        {
            sums[i + 1] = nums[i] + sums[i];
        }

        var result = 0;

        for (var i = 0; i < nums.Length; i++)
        for (var j = i + 1; j <= nums.Length; j++)
        {
            result += (sums[j] - sums[i] == k) ? 1 : 0;
        }

        return result;
    }
}