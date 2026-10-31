using static System.Runtime.InteropServices.CollectionsMarshal;
using static System.StringComparison;

public class Solution
{
    public int NumOfPairs(string[] nums, string target)
    {
        var result = 0;
        var freq = new Dictionary<string, int>(nums.Length);
        var lookup = freq.GetAlternateLookup<ReadOnlySpan<char>>();

        foreach (var num in nums)
        {
            if (target.EndsWith(num, Ordinal))
            {
                var pair = target.AsSpan(..^num.Length);
                lookup.TryGetValue(pair, out var count);
                result += count;
            }

            if (target.StartsWith(num, Ordinal))
            {
                var pair = target.AsSpan(num.Length..);
                lookup.TryGetValue(pair, out var count);
                result += count;
            }

            GetValueRefOrAddDefault(freq, num, out _)++;
        }

        return result;
    }
}