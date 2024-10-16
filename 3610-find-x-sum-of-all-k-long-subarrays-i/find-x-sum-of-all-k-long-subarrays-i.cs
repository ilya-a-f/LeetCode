public class Solution
{
    public int[] FindXSum(int[] nums, int k, int x)
    {
        var result = new List<int>();
        var freq = new Dictionary<int, int>();

        for (var i = 0; i < nums.Length; i++)
        {
            freq.TryAdd(nums[i], 0);
            freq[nums[i]] += 1;

            if (i - k >= 0)
                freq[nums[i - k]] -= 1;

            if (i >= k - 1)
                result.Add(XSum());
        }

        return result.ToArray();

        int XSum() => freq
            .OrderByDescending(kv => (kv.Value, kv.Key))
            .Take(x)
            .Sum(kv => kv.Key * kv.Value);
    }
}