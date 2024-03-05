public class Solution
{
    public int MinimumLength(ReadOnlySpan<char> s) =>
        s is [var a, .., var z] && a == z ? MinimumLength(s.Trim(a)) : s.Length;
}