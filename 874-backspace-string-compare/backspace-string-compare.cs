public class Solution
{
    public bool BackspaceCompare(string s, string t)
    {
        var es = BackwardedChars(s);
        var et = BackwardedChars(t);
        return es.SequenceEqual(et);
    }

    public IEnumerable<char> BackwardedChars(string str)
    {
        var backspaces = 0;

        for (var i = str.Length - 1; i >= 0; i--)
        {
            if (str[i] == '#')
                backspaces += 1;
            else if (backspaces > 0)
                backspaces -= 1;
            else
                yield return str[i];
        }
    }
}