public class Solution
{
    public string[] UncommonFromSentences(string s1, string s2)
    {
        var freq = new Dictionary<string, int>();
        Array.ForEach(s1.Split(), w => freq[w] = freq.GetValueOrDefault(w) + 1);
        Array.ForEach(s2.Split(), w => freq[w] = freq.GetValueOrDefault(w) + 1);
        return freq.Where(kv => kv.Value == 1).Select(kv => kv.Key).ToArray();
    }
}