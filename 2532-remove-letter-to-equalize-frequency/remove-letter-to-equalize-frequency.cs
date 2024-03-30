public class Solution
{
    public bool EqualFrequency(string word)
    {
        var freq = word
            .GroupBy(c => c)
            .GroupBy(f => f.Count())
            .ToDictionary(g => g.Key, g => g.Count());

        var min = freq.MinBy(kv => kv.Key);
        var max = freq.MaxBy(kv => kv.Key);

        return freq.Count == 1 && (freq.ContainsKey(1) || freq.ContainsValue(1)) ||
            freq.Count == 2 && (max.Key - 1 == min.Key && max.Value == 1) ||
            freq.Count == 2 && min.Key == 1 && min.Value == 1;
    }
}