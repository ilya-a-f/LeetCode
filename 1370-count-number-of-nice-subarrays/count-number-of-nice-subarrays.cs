public class Solution
{
    public int NumberOfSubarrays(int[] nums, int k)
    {
        var result = 0;
        var freq = new Dictionary<int, int>();
        var sum = 0;

        foreach (var num in nums.Prepend(0))
        {
            sum += num % 2;
            result += freq.GetValueOrDefault(sum - k);
            freq.TryAdd(sum, 0);
            freq[sum] += 1;
        }

        return result;                
    }
}