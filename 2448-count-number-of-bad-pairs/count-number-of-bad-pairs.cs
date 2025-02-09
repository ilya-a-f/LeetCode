public class Solution
{
    public long CountBadPairs(int[] nums)
    {
        var dict = new Dictionary<int, int>(nums.Length);

        for (var i = 0; i < nums.Length; i++)
        {
            var diff = nums[i] - i;
            dict.TryAdd(diff, 0);
            dict[diff] += 1;
        }

        var n = 1L * nums.Length;
        var result = n * (n - 1) / 2;

        foreach (var (k, v) in dict)
            result -= 1L * v * (v - 1) / 2;

        return result;
    }
}