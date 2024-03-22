public class Solution
{
    public bool ValidPalindrome(string s) => ValidPalindrome(s, true);

    public bool ValidPalindrome(ReadOnlySpan<char> s, bool canDelete)
    {
        while (s.Length > 1)
            if (s[0] == s[^1])
                s = s[1..^1];
            else return
                canDelete && ValidPalindrome(s[1 ..], canDelete: false) ||
                canDelete && ValidPalindrome(s[..^1], canDelete: false);

        return true;
    }
}