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

            if (i - n >= 0)
                cur -= nums[(i - n) % nums.Length];

            max = Math.Max(max, cur);
        }

        return n - max;
    }
}