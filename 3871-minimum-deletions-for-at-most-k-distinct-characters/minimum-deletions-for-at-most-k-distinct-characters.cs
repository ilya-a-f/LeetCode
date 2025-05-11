public class Solution
{
    public int MinDeletion(string s, int k)
    {
        var freq = new Dictionary<char, int>();

        foreach (var c in s)
            freq[c] = freq.GetValueOrDefault(c) + 1;

        return freq.Values.Order().Take(freq.Count - k).Sum();
    }
}