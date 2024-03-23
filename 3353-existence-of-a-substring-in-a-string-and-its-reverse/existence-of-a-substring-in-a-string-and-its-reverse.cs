public class Solution
{
    public bool IsSubstringPresent(string s)
    {
        var hs = new Dictionary<char, char>();

        for (var i = 0; i < s.Length - 1; i++)
        {
            hs[s[i]] = s[i + 1];
            if (hs.GetValueOrDefault(s[i + 1]) == s[i])
                return true;
        }

        return false;
    }
}