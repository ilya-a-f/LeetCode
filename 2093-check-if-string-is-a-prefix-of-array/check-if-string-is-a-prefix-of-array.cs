public class Solution
{
    public bool IsPrefixString(string s, string[] words)
    {
        var k = Enumerable.Range(1, words.Length)
            .FirstOrDefault(k => s.Length == words.Take(k).Sum(w => w.Length));

        return k != 0 && string.Concat(words.Take(k)) == s;        
    }
}