public class Solution
{
    public bool IsPrefixString(string s, string[] words) =>
        Enumerable.Range(1, words.Length).Any(k => s == string.Concat(words.Take(k)));
}