public class Solution
{
    public bool IsPrefixString(ReadOnlySpan<char> s, string[] words, int w = 0) =>
        s.Length == 0 ||
        w < words.Length &&
        s.StartsWith(words[w]) &&
        IsPrefixString(s[words[w].Length..], words, w + 1);
}