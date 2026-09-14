public class Solution
{
    public string LongestPalindrome(string s)
    {
        var result = ReadOnlySpan<char>.Empty;

        for (var i = 0; i < s.Length; i++)
        {
            var palOdd = CheckPalindrome(i, i);
            if (result.Length < palOdd.Length)
                result = palOdd;
            
            var palEven = CheckPalindrome(i, i + 1);
            if (result.Length < palEven.Length)
                result = palEven;
        }

        return new string(result);

        ReadOnlySpan<char> CheckPalindrome(int beg, int end)
        {
            if (beg < 0 || beg >= s.Length ||
                end < 0 || end >= s.Length ||
                beg > end || s[beg] != s[end])
                return "";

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