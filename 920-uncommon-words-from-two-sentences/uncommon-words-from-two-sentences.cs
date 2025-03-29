public class Solution
{
    public string[] UncommonFromSentences(string s1, string s2)
    {
        var r = new HashSet<string>();
        var u = new HashSet<string>();
        Array.TrueForAll(s1.Split(), w => u.Add(w) && r.Add(w) || !r.Contains(w) || r.Remove(w));
        Array.TrueForAll(s2.Split(), w => u.Add(w) && r.Add(w) || !r.Contains(w) || r.Remove(w));
        return r.ToArray();
    }
}