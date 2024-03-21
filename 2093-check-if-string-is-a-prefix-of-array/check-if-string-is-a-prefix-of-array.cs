public class Solution
{
    public bool IsPrefixString(string s, string[] words) =>
        Enumerable.Range(1, words.Length)
            .Any(k => words.Take(k).SelectMany(c => c).SequenceEqual(s));
}