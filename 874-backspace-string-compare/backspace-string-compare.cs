public class Solution
{
    public bool BackspaceCompare(string s, string t)
    {
        var seq1 = ReverseSeq(s);
        var seq2 = ReverseSeq(t);
        return seq1.SequenceEqual(seq2);
    }

    public IEnumerable<char> ReverseSeq(string s)
    {
        var backspace = 0;

        for (var i = s.Length - 1; i >= 0; i--)
        {
            if (s[i] == '#')
                backspace += 1;
            else if (backspace > 0)
                backspace -= 1;
            else
                yield return s[i];
        }
    }
}