public class Solution
{
    public bool IsPrefixString(string s, string[] words)
    {
        var l = 0;
        var k = words.Count(w => (l += w.Length) <= s.Length);
        return string.Concat(words.Take(k)) == s;
    }
}