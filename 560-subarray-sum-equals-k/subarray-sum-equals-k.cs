public class Solution
{
    public int SubarraySum(int[] nums, int k)
    {
        var result = 0;
        var freq = new Dictionary<int, int>();
        var sum = 0;

        foreach (var num in nums.Prepend(0))
        {
            sum += num;
            result += freq.GetValueOrDefault(sum - k);
            freq.TryAdd(sum, 0);
            freq[sum] += 1;
        }

        return result;
    }
}