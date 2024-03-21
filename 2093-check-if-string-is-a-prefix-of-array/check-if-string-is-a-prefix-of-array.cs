public class Solution
{
    public bool IsPrefixString(string s, string[] words)
    {
        var len = s.Length;
        var k = words.TakeWhile(word => (len -= word.Length) >= 0).Count();
        return k != 0 && string.Concat(words.Take(k)) == s;
    }
}