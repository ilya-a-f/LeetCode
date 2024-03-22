public class Solution
{
    public bool ValidPalindrome(ReadOnlySpan<char> s, bool canDelete = true)
    {
        while (s.Length > 1)
            if (s[0] == s[^1])
                s = s[1..^1];
            else return
                canDelete && ValidPalindrome(s[1 ..], false) ||
                canDelete && ValidPalindrome(s[..^1], false);

        return true;
    }
}