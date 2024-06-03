public class Solution
{
    public int AppendCharacters(string s, string t)
    {
        var j = 0;

        for (var i = 0; i < s.Length && j < t.Length; i++)
            if (s[i] == t[j])
                j += 1;

        return t.Length - j;        
    }
}