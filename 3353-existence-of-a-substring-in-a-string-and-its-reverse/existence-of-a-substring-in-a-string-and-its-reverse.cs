public class Solution
{
    public bool IsSubstringPresent(string s)
    {
        var set = new HashSet<(char, char)>();

        for (var i = 1; i < s.Length; i++)
        {
            set.Add((s[i - 1], s[i]));
            if (set.Contains((s[i], s[i - 1])))
                return true;
        }

        return false;            
    }
}