public class Solution
{
    public int LongestCommonPrefix(string s, string t)
    {
        var prefix = 0;
        var skipped = 0;

        while (prefix + skipped < s.Length && prefix < t.Length)
        {
            if (s[prefix + skipped] == t[prefix])
                prefix += 1;
            else if (skipped == 0)
                skipped += 1;
            else
                break;
        }

        return prefix;
    }
}