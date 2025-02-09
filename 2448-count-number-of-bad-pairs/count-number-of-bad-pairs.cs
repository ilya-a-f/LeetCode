public class Solution
{
    public long CountBadPairs(int[] nums)
    {
        var result = 1L * nums.Length * (nums.Length - 1) / 2;
        var dict = new Dictionary<int, int>();

        for (var i = 0; i < nums.Length; i++)
        {
            var diff = nums[i] - i;
            dict.TryAdd(diff, 0);
            result -= dict[diff];
            dict[diff] += 1;
        }

        return result;
    }
}