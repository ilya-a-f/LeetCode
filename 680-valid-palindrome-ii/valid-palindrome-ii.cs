public class Solution
{
    public bool ValidPalindrome(ReadOnlySpan<char> s, bool deleted = false)
    {
        while (!s.IsEmpty)
        {
            if (s.Length == 0 || s.Length == 1)
            {
                return true;
            }

            if (s[0] == s[^1])
            {
                s = s[1..^1];
            }
            else
            {
                return !deleted &&
                (
                    ValidPalindrome(s[1 ..], deleted: true) ||
                    ValidPalindrome(s[..^1], deleted: true)
                );
            }
        }

        return true;
    }
}