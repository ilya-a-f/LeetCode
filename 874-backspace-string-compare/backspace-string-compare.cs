public class Solution
{
    public bool BackspaceCompare(string s, string t)
    {
        var seq1 = ReverseTyped(s);
        var seq2 = ReverseTyped(t);
        return seq1.SequenceEqual(seq2);
    }

    public IEnumerable<char> ReverseTyped(string str)
    {
        var backspace = 0;

        for (var i = str.Length - 1; i >= 0; i--)
        {
            if (str[i] == '#')
                backspace += 1;
            else if (backspace > 0)
                backspace -= 1;
            else
                yield return str[i];
        }
    }
}