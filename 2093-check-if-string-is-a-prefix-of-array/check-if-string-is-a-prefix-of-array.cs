public class Solution
{
    public bool IsPrefixString(ReadOnlySpan<char> s, ReadOnlySpan<string> words) =>
        s.IsEmpty ||
        words.Length > 0 &&
        s.StartsWith(words[0]) &&
        IsPrefixString(s[words[0].Length..], words[1..]);
}