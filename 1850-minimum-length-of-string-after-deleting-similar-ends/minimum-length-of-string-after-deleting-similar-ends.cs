public class Solution
{
    public int MinimumLength(ReadOnlySpan<char> s) => s switch
    {
        _ when s.Length == 0 => 0,
        _ when s.Length == 1 => 1,
        [var _1, .., var _2] when _1 == _2 => MinimumLength(s.Trim(_1)),
        _ => s.Length,
    };
}