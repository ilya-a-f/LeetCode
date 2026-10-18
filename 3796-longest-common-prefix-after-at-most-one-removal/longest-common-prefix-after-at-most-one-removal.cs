public class Solution
{
    const int MaxRemoval = 1;

    public int LongestCommonPrefix(string s, string t)
    {
        var prefix = 0;
        var removed = 0;

        foreach (var c in s)
        {
            if (prefix < t.Length && c == t[prefix])
                prefix += 1;
            else if (removed < MaxRemoval)
                removed += 1;
            else
                break;
        }

        return prefix;
    }
}