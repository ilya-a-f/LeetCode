public class Solution
{
    public bool ValidPalindrome(string s) => ValidPalindrome(s, true);

    bool ValidPalindrome(ReadOnlySpan<char> s, bool @continue) => s switch
    {
        [] or [_] => true,
        [var a, .., var b] when a == b => ValidPalindrome(s[1..^1], @continue),
        [var a, .., var b] when a != b && !@continue => false,
        _ => (ValidPalindrome(s[1..], false) || ValidPalindrome(s[..^1], false)),
    };
}