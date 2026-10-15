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
            while (beg >= 0 && end < s.Length)
            {
                if (s[beg] != s[end])
                    break;

                beg -= 1;
                end += 1;
            }

            return (end - beg) / 2;
        }
    }
}