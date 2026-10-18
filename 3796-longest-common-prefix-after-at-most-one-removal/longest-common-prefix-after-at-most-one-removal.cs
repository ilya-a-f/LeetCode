public class Solution
{
    public int LongestCommonPrefix(string s, string t)
    {
        var prefix = 0;
        var removed = 0;
        const int MaxRemoval = 1;

        while (prefix + removed < s.Length && prefix < t.Length)
        {
            if (s[prefix + removed] == t[prefix])
                prefix++;
            else if (removed < MaxRemoval)
                removed++;
            else
                break;
        }

        return prefix;
    }
}