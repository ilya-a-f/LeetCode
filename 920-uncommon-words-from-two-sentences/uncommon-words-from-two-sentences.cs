public class Solution
{
    public string[] UncommonFromSentences(string s1, string s2)
    {
        var result = new HashSet<string>();
        var unique = new HashSet<string>();
        Array.TrueForAll(s1.Split(), w => unique.Add(w) && result.Add(w) || !result.Contains(w) || result.Remove(w));
        Array.TrueForAll(s2.Split(), w => unique.Add(w) && result.Add(w) || !result.Contains(w) || result.Remove(w));
        return result.ToArray();
    }
}