public class Solution
{
    public bool IsPalindromic(string s)
    {
        for (var i = 0; i < s.Length; i++)
        {
            var j = s.Length - i - 1;

            if (!IsPalindromic(s[i], s[j]))
                return false;
        }

        return true;
    }

    public bool IsPalindromic(char a, char b)
    {
        for (var i = 0; i < 8; i++)
        {
            var j = 7 - i;

            if (((a >> i) & 1) != ((b >> j) & 1))
                return false;
        }

        return true;
    }
}