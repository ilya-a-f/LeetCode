public class Solution
{
    public long[] FindPrefixScore(int[] nums)
    {
        var n = nums.Length;
        var ans = new long[n];
        long max = 0L, sum = 0L;

        for (var i = 0; i < n; i++)
        {
            max = Math.Max(max, nums[i]);
            ans[i] = sum += nums[i] + max;
        }

        return ans;
    }
}