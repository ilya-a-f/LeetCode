public class Solution
{
    const int MaxRemoval = 1;

    public int LongestCommonPrefix(string s, string t)
    {
        var prefix = 0;
        var removed = 0;

        while (prefix + removed < s.Length && prefix < t.Length)
        {
            if (s[prefix + removed] == t[prefix])
                prefix += 1;
            else if (removed < MaxRemoval)
                removed += 1;
            else
                break;
        }

        return prefix;
    }
}