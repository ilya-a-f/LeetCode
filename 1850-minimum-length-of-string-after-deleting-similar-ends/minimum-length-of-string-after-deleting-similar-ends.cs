public class Solution
{
    public int MinimumLength(ReadOnlySpan<char> s) =>
        s.Length > 1 && s[0] == s[^1] ? MinimumLength(s.Trim(s[0])) : s.Length;
}