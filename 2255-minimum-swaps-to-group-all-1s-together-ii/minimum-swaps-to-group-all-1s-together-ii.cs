public class Solution
{
    public int MinSwaps(int[] nums)
    {
        var max = 0;
        var cur = 0;
        var n = nums.Sum();

        for (var i = 0; i < nums.Length + n; i++)
        {
            cur += nums[i % nums.Length];
            cur -= nums.ElementAtOrDefault(i - n);

            max = Math.Max(max, cur);
        }

        return n - max;
    }
}