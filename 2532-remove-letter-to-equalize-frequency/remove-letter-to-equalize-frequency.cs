public class Solution
{
    public bool EqualFrequency(string word)
    {
        var freq = word
            .GroupBy(c => c)
            .ToDictionary(g => g.Key, g => g.Count());

        return freq.Keys.Any(ch => freq
            .Select(kv => kv.Key == ch ? kv.Value - 1 : kv.Value)
            .Where(v => v != 0)
            .ToHashSet().Count() == 1);
    }
}