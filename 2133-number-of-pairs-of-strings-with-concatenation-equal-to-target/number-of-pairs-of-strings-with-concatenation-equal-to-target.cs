using static System.Runtime.InteropServices.CollectionsMarshal;

public class Solution
{
    public int NumOfPairs(string[] nums, string target)
    {
        var result = 0;
        var dict = new Dictionary<string, int>();
        var lookup = dict.GetAlternateLookup<ReadOnlySpan<char>>();

        foreach (var num in nums)
        {
            if (target.StartsWith(num))
            {
                var pair = target.AsSpan(num.Length..);
                lookup.TryGetValue(pair, out var count);
                result += count;
            }

            if (target.EndsWith(num))
            {
                var pair = target.AsSpan(..^num.Length);
                lookup.TryGetValue(pair, out var count);
                result += count;
            }

            GetValueRefOrAddDefault(dict, num, out _)++;
        }

        return result;
    }
}