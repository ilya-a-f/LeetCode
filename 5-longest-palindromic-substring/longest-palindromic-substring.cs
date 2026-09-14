public class Solution
{
    public string LongestPalindrome(string s)
    {
        var result = "".AsSpan();

        for (var i = 0; i < s.Length; i++)
        {
            var p1 = GetLongestOddPalindrome(i);
            if (result.Length < p1.Length)
                result = p1;

            var p2 = GetLongestEvenPalindrome(i);
            if (result.Length < p2.Length)
                result = p2;
        }

        return new string(result);

        ReadOnlySpan<char> GetLongestOddPalindrome(int i)
        {
            var beg = i;
            var end = i;

            while (beg - 1 >= 0 &&
                end + 1 < s.Length &&
                s[beg - 1] == s[end + 1])
            {
                beg -= 1;
                end += 1;
            }

            return s.AsSpan(beg..(end + 1));
        }

        ReadOnlySpan<char> GetLongestEvenPalindrome(int i)
        {
            if (i + 1 >= s.Length || s[i] != s[i + 1])
                return "";

            var beg = i;
            var end = i + 1;

            while (beg - 1 >= 0 &&
                end + 1 < s.Length &&
                s[beg - 1] == s[end + 1])
            {
                beg -= 1;
                end += 1;
            }

            return s.AsSpan(beg..(end + 1));
        }
    }
}