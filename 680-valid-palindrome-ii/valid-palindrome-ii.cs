public class Solution
{
    public bool ValidPalindrome(ReadOnlySpan<char> s, bool deleted = false)
    {
        while (s.Length > 1)
            if (s[0] == s[^1])
                s = s[1..^1];
            else return deleted ? false :
                ValidPalindrome(s[1 ..], true) ||
                ValidPalindrome(s[..^1], true);

        return true;
    }
}