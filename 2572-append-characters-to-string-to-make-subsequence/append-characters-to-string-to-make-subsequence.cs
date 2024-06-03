public class Solution
{
    public int AppendCharacters(string s, string t)
    {
        var i = 0;

        foreach (var c in s)
            if (c == t[i] && ++i == t.Length)
                break;

        return t.Length - i;
    }
}