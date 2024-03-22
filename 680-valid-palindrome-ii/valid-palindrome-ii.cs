public class Solution
{
    public bool ValidPalindrome(ReadOnlySpan<char> s, bool deleted = false) => s switch
    {
        [] or [_] => true,
        [var a, .., var b] when a == b => ValidPalindrome(s[1..^1], deleted),
        [var a, .., var b] when a != b => !deleted &&
        (
            ValidPalindrome(s[1 ..], deleted: true) ||
            ValidPalindrome(s[..^1], deleted: true)
        ),
    };
}