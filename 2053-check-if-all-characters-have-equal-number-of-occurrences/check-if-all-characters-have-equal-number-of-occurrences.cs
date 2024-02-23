public class Solution
{
    public bool AreOccurrencesEqual(string s)
    {
        var freq = new Dictionary<char, int>();

        foreach (var c in s)
        {
            var f = freq.GetValueOrDefault(c);
            freq[c] = f + 1;
        }

        var v = freq.First().Value;
        return freq.Values.All(f => f == v);
    }
}