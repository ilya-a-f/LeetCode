public class Solution
{
    public bool EqualFrequency(string word)
    {
        var freq = word
            .GroupBy(c => c)
            .GroupBy(f => f.Count())
            .ToDictionary(g => g.Key, g => g.Count());

        if (freq.Count == 1 && (freq.ContainsKey(1) || freq.ContainsValue(1)))
            return true;

        if (freq.Count > 2)
            return false;

        var min = freq.MinBy(kv => kv.Key);
        var max = freq.MaxBy(kv => kv.Key);

        if (max.Key - 1 == min.Key && max.Value == 1)
            return true;

        if (min.Key == 1 && min.Value == 1)
            return true;


        return false;
    }
}