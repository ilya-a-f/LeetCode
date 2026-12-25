public class Solution
{
    public long MinCost(int[] nums)
    {
        var n = nums.Length;
        var prefix = new long[n];
        var suffix = new long[n];
        var result = long.MaxValue;

        for (var i = 1; i < n; i++)
        {
            var j = n - i - 1;

            if (nums[i] == nums[i - 1])
                prefix[i] = prefix[i - 1];
            else
                prefix[i] = 1L * i * nums[i];

            if (nums[j] == nums[j + 1])
                suffix[j] = suffix[j + 1];
            else
                suffix[j] = 1L * i * nums[j];
        }

        for (var i = 1; i < n - 1; i++)
        {
            var cost = prefix[i] + suffix[i];
            result = Math.Min(result, cost);
        }

        // Console.WriteLine(string.Join(",", prefix));
        // Console.WriteLine(string.Join(",", suffix));
        return result;
    }
}