public class Solution
{
    public bool ValidPalindrome(string s) => ValidPalindrome(s, false);

    public bool ValidPalindrome(ReadOnlySpan<char> s, bool stop) => s switch
    {
        [] or [_] => true,
        [var a, .., var b] when a != b && stop => false,
        [var a, .., var b] when a == b => ValidPalindrome(s[1..^1], stop),
        _ => (ValidPalindrome(s[1..], true) || ValidPalindrome(s[..^1], true)),
    };
}