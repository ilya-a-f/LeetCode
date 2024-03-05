public class Solution
{
    public int MinimumLength(ReadOnlySpan<char> s) => s switch
    {
        [var a, .., var z] when a == z => MinimumLength(s.Trim(a)),
        _ => s.Length,
    };
}