public class Solution
{
    public int MinimumLength(ReadOnlySpan<char> s) =>
        s is [var a, .., var b] && a == b ? MinimumLength(s.Trim(a)) : s.Length;
}