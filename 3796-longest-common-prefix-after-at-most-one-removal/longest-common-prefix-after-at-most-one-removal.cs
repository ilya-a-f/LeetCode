public class Solution
{
    public int LongestCommonPrefix(string s, string t)
    {
        int sIdx = 0, tIdx = 0;

        while (sIdx < s.Length && tIdx < t.Length)
        {
            if (s[sIdx] == t[tIdx])
            {
                sIdx++;
                tIdx++;
            }
            else if (tIdx == sIdx)
                sIdx += 1;
            else
                break;
        }

        return tIdx;
    }
}