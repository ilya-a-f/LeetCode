public class Solution
{
    public bool IsSubstringPresent(string s)
    {
        var hs = new HashSet<(char, char)>();

        for (var i = 0; i < s.Length - 1; i++)
        {
            hs.Add((s[i], s[i + 1]));
            if (hs.Contains((s[i + 1], s[i])))
                return true;
        }

        return false;
    }
}