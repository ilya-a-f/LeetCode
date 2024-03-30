public class Solution
{
    public bool EqualFrequency(string word)
    {
        var freq = word
            .GroupBy(c => c)
            .ToDictionary(g => g.Key, g => g.Count());

        foreach (var ch in freq.Keys)
        {
            freq[ch] -= 1;

            var first = freq.First(kv => kv.Value != 0).Value;
            if (freq.All(kv => kv.Value == first || kv.Value == 0))
            {
                return true;
            }

            freq[ch] += 1;
        }

        return false;
    }
}