public class Solution
{
    public int CountSubstrings(string s)
    {
        var result = 0;

        for (var i = 0; i < s.Length; i++)
        {
            result += CountPalindromes(i, i);
            result += CountPalindromes(i, i + 1);
        }

        return result;

        int CountPalindromes(int beg, int end)
        {
            for (; beg >= 0 && end < s.Length; beg--, end++)
            {
                if (s[beg] != s[end])
                    break;
            }

            return (end - beg) / 2;
        }
    }
}