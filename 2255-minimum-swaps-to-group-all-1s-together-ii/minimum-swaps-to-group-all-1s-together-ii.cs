public class Solution
{
    public int MinSwaps(int[] nums)
    {
        var max = 0;
        var cur = 0;
        var sum = nums.Sum();

        for (var i = 0; i < nums.Length + sum; i++)
        {
            cur += nums.ElementAt(i % nums.Length);
            cur -= nums.ElementAtOrDefault(i - sum);
            max  = Math.Max(max, cur);
        }

        return sum - max;
    }
}