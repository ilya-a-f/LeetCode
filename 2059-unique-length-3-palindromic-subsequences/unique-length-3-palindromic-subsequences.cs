public class Solution
{
    public int CountPalindromicSubsequence(string s)
    {
        var result = 0;

        for (var c = 'a'; c <= 'z'; c++)
        {
            var beg = s.IndexOf(c);
            var end = s.LastIndexOf(c);

            if (beg == end)
                continue;

            var mid = 0;

            for (var j = beg + 1; j < end; j++)
            {
                if ((mid & 1 << s[j]) == 0)
                {
                    mid |= 1 << s[j];
                    result += 1;
                }
            }
        }

        return result;
    }
}