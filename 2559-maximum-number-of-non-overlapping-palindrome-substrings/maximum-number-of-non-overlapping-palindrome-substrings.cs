public class Solution
{
    public int MaxPalindromes(string s, int k)
    {
        var result = 0;

        for (var index = 0; index < s.Length; index++)
        {
            if (IsPalindrome(index, index + k - 1))
            {
                index += k - 1;
                result += 1;
            }
            else if (IsPalindrome(index, index + k))
            {
                index += k;
                result += 1;
            }
        }

        return result;

        bool IsPalindrome(int start, int end)
        {
            if (end >= s.Length)
                return false;

            for (; start < end; start++, end--)
            {
                if (s[start] != s[end])
                    return false;
            }

            return true;
        }
    }
}