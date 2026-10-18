public class Solution
{
    public int LongestCommonPrefix(string s, string t)
    {
        var sIdx = 0;
        var tIdx = 0;

        while (sIdx < s.Length && tIdx < t.Length)
        {
            if (s[sIdx] == t[tIdx])
            {
                sIdx++;
                tIdx++;
                continue;
            }

            if (tIdx - sIdx != 0)
                break;
            
            sIdx += 1;
        }

        return tIdx;
    }
}