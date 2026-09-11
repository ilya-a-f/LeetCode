public class Solution
{
    public long[] FindPrefixScore(int[] nums)
    {
        var max = 0L;
        var sum = 0L;
        var n = nums.Length;
        var ans = new long[n];

        for (var i = 0; i < n; i++)
        {
            max = Math.Max(max, nums[i]);
            ans[i] = sum += nums[i] + max;
        }

        return ans;
    }
}