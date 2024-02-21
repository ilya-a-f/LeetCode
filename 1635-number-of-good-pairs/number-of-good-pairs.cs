public class Solution
{
    public int NumIdenticalPairs(int[] nums)
    {
        var freq = new Dictionary<int, int>();

        foreach (var num in nums)
        {
            var count = freq.GetValueOrDefault(num);
            freq[num] = count += 1;
        }

        return freq.Values.Select(f => f * (f - 1) / 2).Sum();
    }
}