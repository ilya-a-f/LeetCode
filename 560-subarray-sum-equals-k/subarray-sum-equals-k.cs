public class Solution
{
    public int SubarraySum(int[] nums, int k)
    {
        var freq = new Dictionary<int, int>();
        freq[0] = 1;

        var sum = 0;
        var result = 0;

        for (var i = 0; i < nums.Length; i++)
        {
            sum += nums[i];
            result += freq.GetValueOrDefault(sum - k);
            freq.TryAdd(sum, 0);
            freq[sum] += 1;
        }

        return result;
    }
}