public class Solution
{
    public long CountBadPairs(int[] nums)
    {
        var dict = new Dictionary<int, int>();

        for (var i = 0; i < nums.Length; i++)
        {
            var diff = nums[i] - i;
            dict.TryAdd(diff, 0);
            dict[diff] += 1;
        }

        var result = 1L * nums.Length * (nums.Length - 1) / 2;
        foreach (var n in dict.Values)
            result -= 1L * n * (n - 1) / 2;

        return result;
    }
}