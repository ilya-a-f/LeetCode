public class Solution
{
    public bool ValidPalindrome(ReadOnlySpan<char> s, bool deleted = false) => s switch
    {
        [] => true,
        [var a] => true,
        [var a, .., var b] when a == b => ValidPalindrome(s[1..^1], deleted),
        [var a, .., var b] when a != b => deleted ? false :
            ValidPalindrome(s[1..], true) || ValidPalindrome(s[..^1], true),
    };
}