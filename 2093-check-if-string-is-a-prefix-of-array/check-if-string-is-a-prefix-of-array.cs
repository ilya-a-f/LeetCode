public class Solution
{
    public bool IsPrefixString(string s, string[] words)
    {
        var l = s.Length;
        var k = words.Count(w => (l -= w.Length) >= 0);
        return string.Concat(words.Take(k)) == s;
    }
}